using Raylib_cs;
using System.Numerics;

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

	// Block id -> vertices of all its visible faces. No GPU stuff here.
	public Dictionary<int, List<(Vector3 pos, Vector2 uv)>> VisibleFaces() {
		var result = new Dictionary<int, List<(Vector3, Vector2)>>();
		for(int x = startx; x < startx + SIZE; x++)
		for(int y = 0; y < WorldManage.HEIGHT; y++)
		for(int z = startz; z < startz + SIZE; z++) {
			if (!WorldManage.IsSolid(x, y, z)) continue;
			int id = WorldManage.WorldData[x, y, z];
			foreach (var (side, corners) in Faces) {
				if (WorldManage.IsSolid(x + (int)side.X, y + (int)side.Y, z + (int)side.Z)) continue;
				if (!result.TryGetValue(id, out var verts)) result[id] = verts = new();
				foreach (int i in Triangles)
					verts.Add((new Vector3(x, y, z) + corners[i], CornerUV[i]));
			}
		}
		return result;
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
