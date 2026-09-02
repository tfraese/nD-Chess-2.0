using System.Collections.Generic;
using UnityEngine;

public class PreviewMesh : MonoBehaviour
{
	private Mesh boardMesh;

	public void Awake()
	{
		
	}

	public enum EXTRUDE_TYPE {
		EXTRUDE,
		ENCASE
	}

	public void UpdateBoard(int[] dimensions, Vector3[] offsets, float thickness)
	{
		if (boardMesh == null)
		{
			Destroy(boardMesh);
		}
		boardMesh = GenerateBoard(dimensions, offsets, thickness);
		GetComponent<MeshFilter>().mesh = boardMesh;
	}
	private Mesh GenerateBoard(int[] dimensions, Vector3[] offsets, float thickness)
	{
		if (boardMesh != null)
		{
			// Destroy the old mesh to prevent memory leaks
			Destroy(boardMesh);
		}

		if (dimensions == null || dimensions.Length == 0)
		{
			Debug.LogError("Invalid dimensions supplied to mesh gen");
			return null;
		}
		if (offsets == null || offsets.Length !=  dimensions.Length)
		{
			// TODO: Fall back to auto calculation if offsets are null or mismatched.
			Debug.LogError("Dimension mismatch between dimensions and offsets in mesh gen");
			return null;
		}

		int xWidth = dimensions[0];
		int yWidth = dimensions.Length > 1 ? dimensions[1] : 1;

		Vector3 xOffset = offsets[0];
		Vector3 yOffset = offsets.Length > 1 ? offsets[1] : Vector3.forward;

		// Generate a base quad to extrude
		Mesh mesh = GenerateQuad(xOffset, xWidth, yOffset, yWidth);

		int currentSquareCount = 1;

		for (int dim = 2; dim <  dimensions.Length; dim++)
		{
			// Save a reference to the old mesh to cleanup
			Mesh oldMesh = mesh;

			// Apply the duplication to the mesh
			mesh = Duplicate(mesh, offsets[dim], dimensions[dim], currentSquareCount);
			
			// Destroy the old mesh
			Destroy(oldMesh);
			currentSquareCount *= dimensions[dim];
		}

		// Perform and extrusion
		// TODO link the size to the editor
		Extrude(mesh, Vector3.down * Mathf.Clamp01(thickness), EXTRUDE_TYPE.EXTRUDE);

		// recalculate the bounds and normal for unities built in engine
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();

		return mesh;
	}

	/// <summary>
	/// Generates a base quad to extrude into larger boards. 
	/// </summary>
	/// <returns></returns>
	public Mesh GenerateQuad(Vector3 xHat, int xWidth, Vector3 zHat, int yWidth)
	{
		Mesh mesh = new Mesh();
		mesh.name = "Quad";

		// 2. Define the 4 Vertices (Corners of the quad)
		Vector3[] vertices = new Vector3[4]
		{
			Vector3.zero,					// Bottom-Left (Index 0)
            zHat * yWidth,					// Top-Left    (Index 1)
            xHat * xWidth + zHat * yWidth,	// Top-Right   (Index 2)
            xHat * xWidth					// Bottom-Right (Index 3)
        };

		// 3. Define Triangles using Vertex Indices (Clockwise Order)
		// A quad is made of 2 triangles: 3 indices per triangle = 6 total indices
		int[] triangles = new int[6]
		{
            // First Triangle (Bottom-Left -> Top-Left -> Top-Right)
            0, 1, 2, 
            
            // Second Triangle (Bottom-Left -> Top-Right -> Bottom-Right)
            0, 2, 3
		};

		// 4. Define UV Coordinates (Maps 2D textures to 3D space)
		Vector2[] uvs = new Vector2[4]
		{
			new Vector2(0, 0), // Maps to Vertex 0
            new Vector2(0, yWidth), // Maps to Vertex 1
            new Vector2(xWidth, yWidth), // Maps to Vertex 2
            new Vector2(xWidth, 0)  // Maps to Vertex 3
        };

		Vector2[] coordinateEncoding = new Vector2[4]
		{
			new Vector2(0,0),
			new Vector2(0,0),
			new Vector2(0,0),
			new Vector2(0,0)
		};

		Vector2[] hypotenuseEncoding = new Vector2[4]
		{
			new Vector2(1,0),
			new Vector2(0,0),
			new Vector2(1,0),
			new Vector2(0,0)
		};

		// 5. Assign data arrays back to the Mesh object
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.uv = uvs;
		mesh.uv2 = coordinateEncoding;
		mesh.uv3 = hypotenuseEncoding;

		return mesh;
	}

	// TODO: Encode square coordinate into uv's for easier rendering.
	// Consider data encoding specifics. Eventually for optimization it may
	// be prudent to form each specific interior board as a single quad for flat
	// cartesian boards. In this case the corner vertices will encode the extreme
	// points, and linear interpolation in shader will be used to determine
	// material. We may even just render things out into a temp texture at game
	// instance startup.

	// TODO: Add an override that skips the bounds and normals if performance
	// deems it neccesary. Update performance deems it neccesary

	// TODO: Instead of duplicating the original mesh, return a new mesh and
	// utilize a built in combine function. We want to be able to generate
	// top face, then bottom, then extrude only top, and combine it all.

	/// <summary>
	/// duplicate all vertices as is from an existing mesh and offset it by the
	/// vector given as offset, count number of times. Analagous to the "array"
	/// blender3d modifier. Does not calculate mesh's bounds and normals
	/// </summary>
	public Mesh Duplicate(Mesh inputMesh, Vector3 offset, int count, int squareCount)
	{


		List<Vector3> verts = new List<Vector3>();
		List<int> tris = new List<int>();
		List<Vector2> uvs = new List<Vector2>();
		List<Vector2> uvs2 = new List<Vector2>();
		List<Vector2> uvs3 = new List<Vector2>();


		// include the original mesh in the vertices
		verts.AddRange(inputMesh.vertices);
		tris.AddRange(inputMesh.triangles);
		uvs.AddRange(inputMesh.uv);
		uvs2.AddRange(inputMesh.uv2);
		uvs3.AddRange(inputMesh.uv3);

		// start at 1 so that multiplying by the vector offset excludes offset * 0.
		// Technically we could start at 1 and add copyIndex*0 but this is marginally
		// more performant. TOO: Determine if we really need to do this
		for (int copyIndex = 1; copyIndex < count; copyIndex++)
		{
			for (int v = 0; v < inputMesh.vertices.Length; v++)
			{
				Vector3 newVertex = inputMesh.vertices[v] + offset * copyIndex;
				verts.Add(newVertex);
			}
			for (int t = 0; t < inputMesh.triangles.Length; t++)
			{
				int newVertexIndex = inputMesh.triangles[t] + inputMesh.vertices.Length * copyIndex;
				tris.Add(newVertexIndex);
			}
			for (int uv = 0; uv < inputMesh.uv.Length; uv++)
			{
				Vector2 newUV = inputMesh.uv[uv];
				uvs.Add(newUV);
			}
			for (int uv = 0; uv < inputMesh.uv.Length; uv++)
			{
				Vector2 newCoordinateEncoding = inputMesh.uv2[uv] + Vector2.right * copyIndex;
				uvs2.Add(newCoordinateEncoding);
			}
			for (int uv = 0; uv < inputMesh.uv.Length; uv++)
			{
				Vector2 newHypotenuseEncoding = inputMesh.uv3[uv];
				uvs3.Add(newHypotenuseEncoding);
			}
		}
	
		// Duplicate the name of the mesh, but also encode op history basics in name
		Mesh mesh = new Mesh();
		mesh.name = inputMesh.name + "-d" + count;

		mesh.vertices = verts.ToArray();
		mesh.triangles = tris.ToArray();
		mesh.uv = uvs.ToArray();
		mesh.uv2 = uvs2.ToArray();
		mesh.uv3 = uvs3.ToArray();

		return mesh;
	}

	public void Extrude(Mesh mesh, Vector3 direction, EXTRUDE_TYPE type)
	{
		List<Vector3> verts = new List<Vector3>();
		List<int> tris = new List<int>();
		List<Vector2> uvs = new List<Vector2>();
		List<Vector2> uvs2 = new List<Vector2>();
		List<Vector2> uvs3 = new List<Vector2>();

		// include the original mesh in the vertices
		verts.AddRange(mesh.vertices);
		tris.AddRange(mesh.triangles);
		uvs.AddRange(mesh.uv);
		uvs2.AddRange(mesh.uv2);
		uvs3.AddRange(mesh.uv3);

		
		List<int> edges = new List<int>();
		int vertexCount = verts.Count;	

		for (int triStart = 0; triStart < tris.Count; triStart =  triStart + 3)
		{
			int triIndex = triStart / 3;
			for (int edge = 0; edge < 3; edge++)
			{
				int A_index = triStart + edge;
				int B_index = triStart + ((edge + 1) % 3);

				int A = tris[A_index];
				int B = tris[B_index];

				// Let me explain, during quad generation, we marked the vertices
				// that composed the hypotenuse in their 3rd uv channel. In each
				// triangle made, only one edge is shared among them, the hypotenuse
				// which means, the only edge that will repeat is that hypotenuse. We
				// can then influence these leftover safe edges without fear of repeat
				bool isEdge = (uvs3[A].x < 0.5) || (uvs3[B].x < 0.5);
				if (isEdge)
				{
					// Because of above we know that we never have to worry about
					// repeat edges. Vertices repeat, but the pairing will define
					// unique edges.
					edges.Add(A);
					edges.Add(B);
				}

			}
		}
		for (int edgeStart = 0; edgeStart < edges.Count; edgeStart = edgeStart + 2)
		{
			int A = edges[edgeStart];
			int B = edges[edgeStart + 1];

			verts.Add(verts[A]);
			verts.Add(verts[B]);

			verts.Add(verts[A] + direction); // copy of start
			verts.Add(verts[B] + direction); // copy of end
			print(vertexCount);

			int ANew = vertexCount;
			vertexCount++;
			int BNew = vertexCount;
			vertexCount++;
			int APrime = vertexCount; // index of copy of start
			vertexCount++;
			int BPrime = vertexCount; // index of copy of end
			vertexCount++;

			print(vertexCount);

			// ANew and BPrime are shared, they should be marked as hyptenuse vertices
			int[] newTris = new int[]
			{
				ANew, BPrime, BNew,
				BPrime, ANew, APrime
			};

			// interpolate between giving the new quad its own coordinates, or copying the scale of the base board
			float uvMinX = type == EXTRUDE_TYPE.ENCASE ? 1 : uvs[A].x;
			float uvMaxX = type == EXTRUDE_TYPE.ENCASE ? 1 : uvs[B].x;

			// WARNING: These additions need to happen to match vertex count.
			// mesh is ASSUMED to have all 3 channels
			uvs.Add(new Vector2(0, 0)); // A
			uvs.Add(new Vector2(1, 0)); // B
			uvs.Add(new Vector2(0, 1)); // A'
			uvs.Add(new Vector2(1, 1)); // B'

			// TODO replace these once we know what they did. Thanks past blake for no comments.
			// I think this is n-1 agonal encoding
			uvs2.Add(new Vector2(0,0));
			uvs2.Add(new Vector2(0,0));
			uvs2.Add(new Vector2(0,0));
			uvs2.Add(new Vector2(0,0));

			// uv3's encode th
			uvs3.Add(new Vector2(1, 0)); // A is shared among triangles
			uvs3.Add(new Vector2(0, 0));
			uvs3.Add(new Vector2(0, 0));
			uvs3.Add(new Vector2(1, 0)); // B' is shared among triangles

			tris.AddRange(newTris);
		}

		mesh.Clear();
		mesh.vertices = verts.ToArray();
		mesh.triangles = tris.ToArray();
		mesh.uv = uvs.ToArray();
		mesh.uv2 = uvs2.ToArray();
		mesh.uv3 = uvs3.ToArray();
	}


}
