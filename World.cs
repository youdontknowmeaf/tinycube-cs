using Raylib_cs;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace tinycube;

// A piece of the world turned into meshes (one mesh per texture).
// Only faces that touch air (or something see-through) end up in a mesh, that's the whole face culling.
public class Chunk {
	public const int Size = 16; // X and Z, chunks are as tall as the world

	private readonly int startx, startz;
	private readonly Dictionary<int, Mesh> meshes = new();
	private static Material material;
	private static int variation_location;

	// The same blocks as in Minecraft. 1 - top and bottom turned in 4 ways, 2 - mirrored, top and bottom also upside down
	private static readonly Dictionary<int, int> Variation = new() {
		[Texture.Find("grass")] = 1,
		[Texture.Find("dirt")] = 1,
		[Texture.Find("sand")] = 1,
		[Texture.Find("stone")] = 2,
		[Texture.Find("bedrock")] = 2,
	};

	// For each face: which neighbour can hide it, then its corners,
	// counter-clockwise from the bottom left (raylib doesn't draw clockwise ones)
	private static readonly (Vector3 side, Vector3[] corners)[] Faces = {
		(new(1, 0, 0),  new Vector3[] { new(1, 0, 1), new(1, 0, 0), new(1, 1, 0), new(1, 1, 1) }),
		(new(-1, 0, 0), new Vector3[] { new(0, 0, 0), new(0, 0, 1), new(0, 1, 1), new(0, 1, 0) }),
		(new(0, 1, 0),  new Vector3[] { new(0, 1, 1), new(1, 1, 1), new(1, 1, 0), new(0, 1, 0) }),
		(new(0, -1, 0), new Vector3[] { new(0, 0, 0), new(1, 0, 0), new(1, 0, 1), new(0, 0, 1) }),
		(new(0, 0, 1),  new Vector3[] { new(0, 0, 1), new(1, 0, 1), new(1, 1, 1), new(0, 1, 1) }),
		(new(0, 0, -1), new Vector3[] { new(1, 0, 0), new(0, 0, 0), new(0, 1, 0), new(1, 1, 0) }),
	};
	private static readonly Vector2[] CornerUV = { new(0, 1), new(1, 1), new(1, 0), new(0, 0) };
	private static readonly int[] Triangles = { 0, 1, 2, 0, 2, 3 }; // 2 triangles out of 4 corners

	public Chunk(int startx, int startz) {
		this.startx = startx;
		this.startz = startz;
	}

	// Raylib's default shader, but it also tells the fragment shader where in the world the pixel is
	private const string VertexShader = @"#version 330
in vec3 vertexPosition;
in vec2 vertexTexCoord;
in vec3 vertexNormal;
in vec4 vertexColor;
uniform mat4 mvp;
out vec2 fragTexCoord;
out vec4 fragColor;
out vec3 position;
flat out vec3 normal;
void main() {
	fragTexCoord = vertexTexCoord;
	fragColor = vertexColor;
	position = vertexPosition;
	normal = vertexNormal;
	gl_Position = mvp * vec4(vertexPosition, 1.0);
}";

	// Raylib's default shader with 2 changes:
	// - it skips see-through pixels. Without it leaves hide what's behind them
	// - like in Minecraft, some textures are turned or mirrored on every block, picked by its position, so they don't look repeated
	private const string FragmentShader = @"#version 330
in vec2 fragTexCoord;
in vec4 fragColor;
in vec3 position;
flat in vec3 normal;
uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform int variation; // see Variation in World.cs
out vec4 finalColor;
void main() {
	vec2 uv = fragTexCoord;
	if (variation != 0) {
		uvec3 block = uvec3(ivec3(floor(position - normal * 0.5))); // half a block in, right on the face it would flicker
		uint random = block.x * 73856093u ^ block.y * 19349663u ^ block.z * 83492791u;
		random = (random ^ (random >> 16)) * 0x45d9f3bu;
		random = (random ^ (random >> 16)) * 0x45d9f3bu;
		random ^= random >> 16;
		bool flat_face = abs(normal.y) > 0.5; // top or bottom
		uv = fract(uv);
		if (variation == 2 && (random & 4u) != 0u) uv.x = 1.0 - uv.x;
		if (flat_face && (random & 1u) != 0u) uv = 1.0 - uv;
		if (flat_face && variation == 1 && (random & 2u) != 0u) uv = vec2(uv.y, 1.0 - uv.x);
		uv = clamp(uv, 0.001, 0.999); // exactly 1 would show the opposite edge
	}
	finalColor = texture(texture0, uv) * colDiffuse * fragColor;
	if (finalColor.a < 0.1) discard;
}";

	// GLSL ES 1.00 (WebGL 1.0) equivalents for WebAssembly
	private const string VertexShaderWeb = @"#version 100
attribute vec3 vertexPosition;
attribute vec2 vertexTexCoord;
attribute vec4 vertexColor;
uniform mat4 mvp;
varying vec2 fragTexCoord;
varying vec4 fragColor;
void main() {
	fragTexCoord = vertexTexCoord;
	fragColor = vertexColor;
	gl_Position = mvp * vec4(vertexPosition, 1.0);
}";

	private const string FragmentShaderWeb = @"#version 100
precision mediump float;
varying vec2 fragTexCoord;
varying vec4 fragColor;
uniform sampler2D texture0;
uniform vec4 colDiffuse;
void main() {
	vec4 texelColor = texture2D(texture0, fragTexCoord);
	if (texelColor.a < 0.1) discard;
	gl_FragColor = texelColor * colDiffuse * fragColor;
}";

	public static void Init() {
		material = Raylib.LoadMaterialDefault();
		material.Shader = Helper.is_web_assembly
			? Raylib.LoadShaderFromMemory(VertexShaderWeb, FragmentShaderWeb)
			: Raylib.LoadShaderFromMemory(VertexShader, FragmentShader);
		variation_location = Raylib.GetShaderLocation(material.Shader, "variation");
	}

	// The same things as in Block.All, but indexed by any id so it's fast
	private static readonly bool[] opaque = new bool[256];
	private static readonly byte[] top = new byte[256], side = new byte[256], bottom = new byte[256];
	private static readonly byte water = Texture.Find(Block.All[Block.Water].Top);

	static Chunk() {
		foreach (var textures in new[] { top, side, bottom })
			Array.Fill(textures, WorldManage.Air); // Air = no face
		for(int id = 0; id < Block.All.Length; id++) {
			Block.Kind kind = Block.All[id];
			opaque[id] = kind.Opaque;
			if (kind.Cross) continue; // not a cube, AddCrosses does it
			top[id] = Texture.Find(kind.Top);
			side[id] = Texture.Find(kind.Side ?? kind.Top);
			bottom[id] = Texture.Find(kind.Bottom ?? kind.Top);
		}
	}

	// Indexed by axis: 0 - X, 1 - Y, 2 - Z
	private static readonly int[] axis_size = { Size, WorldManage.Height, Size };
	private static readonly int[] Stride = { WorldManage.Height * WorldManage.Size, WorldManage.Size, 1 }; // distance between neighbours in WorldData
	private static readonly byte[] layer = new byte[Size * WorldManage.Height]; // reused by every rebuild

	private static int Axis(Vector3 v) {
		return v.X != 0 ? 0 : v.Y != 0 ? 1 : 2;
	}

	// Texture (position in Texture.Map) -> vertices of all its visible faces. No GPU stuff here.
	// Goes through the chunk layer by layer and merges faces with the same texture
	// into big rectangles (greedy meshing), the texture just repeats on them.
	public Dictionary<int, List<(Vector3 pos, Vector2 uv)>> VisibleFaces() {
		var result = new Dictionary<int, List<(Vector3, Vector2)>>();
		var start = new Vector3(startx, 0, startz);
		foreach (var (direction, corners) in Faces) {
			int depth = Axis(direction), right = Axis(corners[1] - corners[0]), up = Axis(corners[3] - corners[0]);
			int width = axis_size[right], height = axis_size[up];
			for(int d = 0; d < axis_size[depth]; d++) {
				if (!FindFaces(start, direction, depth, right, up, d)) continue;

				for(int y = 0; y < height; y++)
				for(int x = 0; x < width; x++) {
					byte id = layer[y * width + x];
					if (id == WorldManage.Air) continue;
					int w = 1, h = 1;
					while (x + w < width && layer[y * width + x + w] == id) w++;
					while (y + h < height && layer.AsSpan((y + h) * width + x, w).IndexOfAnyExcept(id) < 0) h++;
					for(int i = 0; i < h; i++) // already used, don't add them again
						layer.AsSpan((y + i) * width + x, w).Fill(WorldManage.Air);

					Vector3 pos = start, scale = Vector3.One;
					pos[depth] += d; pos[right] += x; pos[up] += y;
					scale[right] = w; scale[up] = h;
					if (!result.TryGetValue(id, out var verts)) result[id] = verts = new();
					foreach (int i in Triangles)
						verts.Add((pos + corners[i] * scale, CornerUV[i] * new Vector2(w, h)));
				}
			}
		}
		AddCrosses(result);
		return result;
	}

	// Saplings and such: 2 crossed pictures, each one twice so it is visible from both sides
	private void AddCrosses(Dictionary<int, List<(Vector3 pos, Vector2 uv)>> result) {
		for(int x = startx; x < startx + Size; x++)
		for(int y = 0; y < WorldManage.Height; y++)
		for(int z = startz; z < startz + Size; z++) {
			int block = WorldManage.WorldData[x, y, z];
			if (block >= Block.All.Length || !Block.All[block].Cross) continue;
			int id = Texture.Find(Block.All[block].Top);
			if (!result.TryGetValue(id, out var verts)) result[id] = verts = new();
			foreach (var (a, b) in new[] { ((0, 0), (1, 1)), ((1, 1), (0, 0)), ((0, 1), (1, 0)), ((1, 0), (0, 1)) }) {
				Vector3[] corners = { new(a.Item1, 0, a.Item2), new(b.Item1, 0, b.Item2), new(b.Item1, 1, b.Item2), new(a.Item1, 1, a.Item2) };
				foreach (int i in Triangles)
					verts.Add((new Vector3(x, y, z) + corners[i], CornerUV[i]));
			}
		}
	}

	// Fills layer with textures of faces visible from the given direction, Air where there is nothing to see
	// AggressiveOptimization: .NET would start with a slow version of it, right when the whole world is being built
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static bool FindFaces(Vector3 start, Vector3 direction, int depth, int right, int up, int d) {
		var world = MemoryMarshal.CreateReadOnlySpan(ref WorldManage.WorldData[0, 0, 0], WorldManage.WorldData.Length);
		Vector3 first = start;
		first[depth] += d;
		int origin = (int)first.X * Stride[0] + (int)first.Y * Stride[1] + (int)first.Z;
		Vector3 next = first + direction;
		bool worldedge = !WorldManage.InWorld((int)next.X, (int)next.Y, (int)next.Z);
		int neighbour = (int)direction[depth] * Stride[depth];
		int width = axis_size[right], height = axis_size[up], stride = Stride[right];
		byte[] textures = direction.Y > 0 ? top : direction.Y < 0 ? bottom : side;
		bool found = false;
		int i = 0;
		for(int y = 0; y < height; y++) {
			int block = origin + y * Stride[up];
			for(int x = 0; x < width; x++, block += stride) {
				byte id = world[block];
				if (id != WorldManage.Air) {
					byte next_id = worldedge ? WorldManage.Air : world[block + neighbour];
					// Same blocks hide each other too, so you don't see walls inside of water
					id = opaque[next_id] || next_id == id ? WorldManage.Air : textures[id];
					found |= id != WorldManage.Air;
				}
				layer[i++] = id;
			}
		}
		return found;
	}

	public void Rebuild() {
		Unload();
		foreach (var (id, verts) in VisibleFaces()) {
			Mesh mesh = new Mesh(verts.Count, verts.Count / 3);
			mesh.AllocVertices();
			mesh.AllocTexCoords();
			mesh.AllocNormals();
			var positions = mesh.VerticesAs<Vector3>();
			var uvs = mesh.TexCoordsAs<Vector2>();
			var normals = mesh.NormalsAs<Vector3>();
			for(int i = 0; i < verts.Count; i++) {
				(positions[i], uvs[i]) = verts[i];
				int first = i - i % 3; // of the triangle
				normals[i] = Vector3.Normalize(Vector3.Cross(verts[first + 1].pos - verts[first].pos, verts[first + 2].pos - verts[first].pos));
			}
			Raylib.UploadMesh(ref mesh, false);
			meshes[id] = mesh;
		}
	}

	// Is any part of the chunk on the screen? viewprojection is what turns world positions into screen ones
	public bool Visible(Matrix4x4 viewprojection) {
		Matrix4x4 m = viewprojection;
		Vector4 x = new(m.M11, m.M12, m.M13, m.M14), y = new(m.M21, m.M22, m.M23, m.M24);
		Vector4 z = new(m.M31, m.M32, m.M33, m.M34), w = new(m.M41, m.M42, m.M43, m.M44);
		// Left, right, bottom, top and near side of the view, positive = inside
		return Inside(w + x) && Inside(w - x) && Inside(w + y) && Inside(w - y) && Inside(w + z);
	}

	// Checks only the corner that is the furthest inside
	private bool Inside(Vector4 plane) {
		return plane.X * (plane.X > 0 ? startx + Size : startx)
			+ plane.Y * (plane.Y > 0 ? WorldManage.Height : 0)
			+ plane.Z * (plane.Z > 0 ? startz + Size : startz)
			+ plane.W >= 0;
	}

	// Water is see-through so it has to be drawn after everything else
	public void Draw(bool onlywater) {
		foreach (var (id, mesh) in meshes) {
			if (id == water != onlywater) continue;
			unsafe {
				material.Maps[(int)MaterialMapIndex.Diffuse].Texture = Texture.Map[id];
			}
			if (variation_location >= 0)
				Raylib.SetShaderValue(material.Shader, variation_location, Variation.GetValueOrDefault(id), ShaderUniformDataType.Int);
			Raylib.DrawMesh(mesh, material, Matrix4x4.Identity);
		}
	}

	public void Unload() {
		foreach (Mesh mesh in meshes.Values)
			Raylib.UnloadMesh(mesh);
		meshes.Clear();
	}
}
