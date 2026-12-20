using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Creates low-poly transition aprons beyond the two Piece 6 bank approach
    /// decks. These patches visually blend the crossing route into the first
    /// district-side ground area. They are static graybox meshes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BankTransitionTerrainGenerator : MonoBehaviour
    {
        [Header("Near and Far Edges (local space)")]
        [SerializeField] private Vector3 nearLeft = new Vector3(-32f, -2f, -28f);
        [SerializeField] private Vector3 nearRight = new Vector3(-32f, -2f, 28f);
        [SerializeField] private Vector3 farLeft = new Vector3(-54f, -1.5f, -38f);
        [SerializeField] private Vector3 farRight = new Vector3(-54f, -1.5f, 38f);

        [Header("Surface Shape")]
        [Range(2, 24)] [SerializeField] private int lengthSegments = 8;
        [Range(2, 12)] [SerializeField] private int widthSegments = 4;
        [Min(0f)] [SerializeField] private float edgeNoise = 0.8f;
        [Min(0f)] [SerializeField] private float centreRise = 0.5f;

        [Header("Second Bank")]
        [SerializeField] private bool generateOppositeBank = true;
        [SerializeField] private Vector3 oppositeOffset = new Vector3(64f, -2f, 0f);

        [Header("Determinism and Collision")]
        [SerializeField] private int seed = 404;
        [SerializeField] private bool generateColliders = false;

        private readonly List<Mesh> generatedMeshes = new List<Mesh>();

        private void Awake()
        {
            if (transform.Find("Generated_Bank_Transition_Terrain") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyGeneratedMeshes();
        }

        [ContextMenu("Rebuild Bank Transition Terrain")]
        public void Rebuild()
        {
            ClearGenerated();

            Transform root = new GameObject("Generated_Bank_Transition_Terrain").transform;
            root.SetParent(transform, false);

            CreatePatch(root, "Near_Bank_Transition", nearLeft, nearRight, farLeft, farRight, seed);

            if (generateOppositeBank)
            {
                CreatePatch(
                    root,
                    "Far_Bank_Transition",
                    nearLeft + oppositeOffset,
                    nearRight + oppositeOffset,
                    farLeft + oppositeOffset,
                    farRight + oppositeOffset,
                    seed + 7919);
            }
        }

        private void CreatePatch(
            Transform root,
            string objectName,
            Vector3 nearA,
            Vector3 nearB,
            Vector3 farA,
            Vector3 farB,
            int patchSeed)
        {
            int rows = lengthSegments + 1;
            int columns = widthSegments + 1;
            Vector3[] vertices = new Vector3[rows * columns];
            Vector2[] uvs = new Vector2[vertices.Length];
            int[] triangles = new int[lengthSegments * widthSegments * 6];

            System.Random random = new System.Random(patchSeed);
            float[] rowNoise = new float[rows];
            for (int i = 0; i < rows; i++)
                rowNoise[i] = ((float)random.NextDouble() * 2f - 1f) * edgeNoise;

            for (int row = 0; row < rows; row++)
            {
                float t = row / (float)lengthSegments;
                Vector3 left = Vector3.Lerp(nearA, farA, t);
                Vector3 right = Vector3.Lerp(nearB, farB, t);
                Vector3 centre = (left + right) * 0.5f;

                for (int column = 0; column < columns; column++)
                {
                    float u = column / (float)widthSegments;
                    float edgeFactor = Mathf.Sin(u * Mathf.PI);
                    Vector3 point = Vector3.Lerp(left, right, u);
                    point.y += centreRise * edgeFactor * Mathf.Sin(t * Mathf.PI);
                    point.y += rowNoise[row] * (1f - edgeFactor * 0.5f);

                    int index = row * columns + column;
                    vertices[index] = point;
                    uvs[index] = new Vector2(u, t);
                }
            }

            int tri = 0;
            for (int row = 0; row < lengthSegments; row++)
            {
                for (int column = 0; column < widthSegments; column++)
                {
                    int a = row * columns + column;
                    int b = a + 1;
                    int c = a + columns;
                    int d = c + 1;

                    AddUpwardTriangle(vertices, triangles, ref tri, a, b, c);
                    AddUpwardTriangle(vertices, triangles, ref tri, b, d, c);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = objectName + "_Mesh";
            mesh.indexFormat = vertices.Length > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            generatedMeshes.Add(mesh);

            GameObject patch = new GameObject(objectName);
            patch.transform.SetParent(root, false);
            MeshFilter filter = patch.AddComponent<MeshFilter>();
            patch.AddComponent<MeshRenderer>();
            filter.sharedMesh = mesh;

            if (generateColliders)
            {
                MeshCollider collider = patch.AddComponent<MeshCollider>();
                collider.sharedMesh = mesh;
            }
        }

        private static void AddUpwardTriangle(
            Vector3[] vertices, int[] triangles, ref int index, int a, int b, int c)
        {
            Vector3 normal = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
            triangles[index++] = a;
            if (normal.y >= 0f)
            {
                triangles[index++] = b;
                triangles[index++] = c;
            }
            else
            {
                triangles[index++] = c;
                triangles[index++] = b;
            }
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_Bank_Transition_Terrain");
            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing.gameObject);
                else DestroyImmediate(existing.gameObject);
            }
            DestroyGeneratedMeshes();
        }

        private void DestroyGeneratedMeshes()
        {
            for (int i = 0; i < generatedMeshes.Count; i++)
            {
                Mesh mesh = generatedMeshes[i];
                if (mesh == null) continue;
                if (Application.isPlaying) Destroy(mesh);
                else DestroyImmediate(mesh);
            }
            generatedMeshes.Clear();
        }
    }
}