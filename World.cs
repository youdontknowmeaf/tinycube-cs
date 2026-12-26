using Raylib_cs;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace tinycube;

// A piece of the world turned into meshes (one mesh per texture).
// Only faces that touch air end up in a mesh, that's the whole face culling.
public class Chunk {
	public const int SIZE = 16; // X and Z, chunks are as tall as the world

	private readonly int startx, startz;
	private readonly Dictionary<int, Mesh> meshes = new();
	private static Material material;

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

	public static void Init() {
		material = Raylib.LoadMaterialDefault();
	}

	// Indexed by axis: 0 - X, 1 - Y, 2 - Z
	private static readonly int[] Size = { SIZE, WorldManage.HEIGHT, SIZE };
	private static readonly int[] Stride = { WorldManage.HEIGHT * WorldManage.SIZE, WorldManage.SIZE, 1 }; // distance between neighbours in WorldData
	private static readonly byte[] layer = new byte[SIZE * WorldManage.HEIGHT]; // reused by every rebuild

	private static int Axis(Vector3 v) {
		return v.X != 0 ? 0 : v.Y != 0 ? 1 : 2;
	}

	// Block id -> vertices of all its visible faces. No GPU stuff here.
	// Goes through the chunk layer by layer and merges faces with the same texture
	// into big rectangles (greedy meshing), the texture just repeats on them.
	public Dictionary<int, List<(Vector3 pos, Vector2 uv)>> VisibleFaces() {
		var result = new Dictionary<int, List<(Vector3, Vector2)>>();
		var start = new Vector3(startx, 0, startz);
		foreach (var (side, corners) in Faces) {
			int depth = Axis(side), right = Axis(corners[1] - corners[0]), up = Axis(corners[3] - corners[0]);
			int width = Size[right], height = Size[up];
			for(int d = 0; d < Size[depth]; d++) {
				if (!FindFaces(start, side, depth, right, up, d)) continue;

				for(int y = 0; y < height; y++)
				for(int x = 0; x < width; x++) {
					byte id = layer[y * width + x];
					if (id == WorldManage.AIR) continue;
					int w = 1, h = 1;
					while (x + w < width && layer[y * width + x + w] == id) w++;
					while (y + h < height && layer.AsSpan((y + h) * width + x, w).IndexOfAnyExcept(id) < 0) h++;
					for(int i = 0; i < h; i++) // already used, don't add them again
						layer.AsSpan((y + i) * width + x, w).Fill(WorldManage.AIR);

					Vector3 pos = start, scale = Vector3.One;
					pos[depth] += d; pos[right] += x; pos[up] += y;
					scale[right] = w; scale[up] = h;
					if (!result.TryGetValue(id, out var verts)) result[id] = verts = new();
					foreach (int i in Triangles)
						verts.Add((pos + corners[i] * scale, CornerUV[i] * new Vector2(w, h)));
				}
			}
		}
		return result;
	}

	// Fills layer with ids of blocks visible from the given side, AIR where there is nothing to see
	// AggressiveOptimization: .NET would start with a slow version of it, right when the whole world is being built
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static bool FindFaces(Vector3 start, Vector3 side, int depth, int right, int up, int d) {
		var world = MemoryMarshal.CreateReadOnlySpan(ref WorldManage.WorldData[0, 0, 0], WorldManage.WorldData.Length);
		Vector3 first = start;
		first[depth] += d;
		int origin = (int)first.X * Stride[0] + (int)first.Y * Stride[1] + (int)first.Z;
		Vector3 next = first + side;
		bool worldedge = !WorldManage.InWorld((int)next.X, (int)next.Y, (int)next.Z);
		int neighbour = (int)side[depth] * Stride[depth];
		int width = Size[right], height = Size[up], stride = Stride[right];
		bool found = false;
		int i = 0;
		for(int y = 0; y < height; y++) {
			int block = origin + y * Stride[up];
			for(int x = 0; x < width; x++, block += stride) {
				byte id = world[block];
				if (id != WorldManage.AIR) {
					if (!worldedge && world[block + neighbour] != WorldManage.AIR) id = WorldManage.AIR;
					else found = true;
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
			var positions = mesh.VerticesAs<Vector3>();
			var uvs = mesh.TexCoordsAs<Vector2>();
			for(int i = 0; i < verts.Count; i++)
				(positions[i], uvs[i]) = verts[i];
			Raylib.UploadMesh(ref mesh, false);
			meshes[id] = mesh;
		}
	}

	public void Draw() {
		foreach (var (id, mesh) in meshes) {
			unsafe {
				material.Maps[(int)MaterialMapIndex.Diffuse].Texture = Texture.map[id];
			}
			Raylib.DrawMesh(mesh, material, Matrix4x4.Identity);
		}
	}

	public void Unload() {
		foreach (Mesh mesh in meshes.Values)
			Raylib.UnloadMesh(mesh);
		meshes.Clear();
	}
}
