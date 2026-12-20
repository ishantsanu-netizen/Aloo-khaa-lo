using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Creates two low-poly shoreline meshes that frame the Aurelis river.
    /// Keep the control points and river width aligned with RiverCorridorGenerator.
    /// This is graybox geometry; final terrain blending and materials come later.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RiverbankGenerator : MonoBehaviour
    {
        [Header("Route (match RiverCorridorGenerator, local space)")]
        [SerializeField] private Vector3[] controlPoints =
        {
            new Vector3(-190f, 1f, -95f),
            new Vector3(-105f, 1f, -35f),
            new Vector3(-15f, 1f, 5f),
            new Vector3(80f, 1f, 65f),
            new Vector3(185f, 1f, 115f)
        };

        [Header("Shoreline Shape")]
        [Min(4f)] [SerializeField] private float riverWidth = 24f;
        [Min(2f)] [SerializeField] private float bankWidth = 16f;
        [Min(0f)] [SerializeField] private float bankHeight = 2.5f;
        [Min(0f)] [SerializeField] private float edgeVariation = 2f;
        [Range(2, 24)] [SerializeField] private int subdivisionsPerSegment = 8;

        [Header("Determinism")]
        [SerializeField] private int seed = 404;

        [Header("Collision")]
        [SerializeField] private bool generateColliders = false;

        private Mesh leftMesh;
        private Mesh rightMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Left_Bank") == null ||
                transform.Find("Generated_Right_Bank") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyMesh(leftMesh);
            DestroyMesh(rightMesh);
        }

        [ContextMenu("Rebuild Riverbanks")]
        public void Rebuild()
        {
            ClearGenerated();

            if (controlPoints == null || controlPoints.Length < 2)
            {
                Debug.LogWarning("RiverbankGenerator needs at least two control points.", this);
                return;
            }

            Vector3[] path = BuildPath();
            leftMesh = BuildBankMesh(path, -1, "Aurelis_Left_Shore");
            rightMesh = BuildBankMesh(path, 1, "Aurelis_Right_Shore");

            CreateBankObject("Generated_Left_Bank", leftMesh);
            CreateBankObject("Generated_Right_Bank", rightMesh);
        }

        private Vector3[] BuildPath()
        {
            int segments = controlPoints.Length - 1;
            int count = segments * subdivisionsPerSegment + 1;
            Vector3[] path = new Vector3[count];
            int index = 0;

            for (int s = 0; s < segments; s++)
            {
                Vector3 p0 = controlPoints[Mathf.Max(0, s - 1)];
                Vector3 p1 = controlPoints[s];
                Vector3 p2 = controlPoints[s + 1];
                Vector3 p3 = controlPoints[Mathf.Min(controlPoints.Length - 1, s + 2)];

                for (int step = 0; step < subdivisionsPerSegment; step++)
                    path[index++] = CatmullRom(p0, p1, p2, p3, step / (float)subdivisionsPerSegment);
            }

            path[index] = controlPoints[controlPoints.Length - 1];
            return path;
        }

        private Mesh BuildBankMesh(Vector3[] path, int sideSign, string meshName)
        {
            const int profilePoints = 3;
            int vertexCount = path.Length * profilePoints;
            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];
            int[] triangles = new int[(path.Length - 1) * (profilePoints - 1) * 6];

            System.Random random = new System.Random(seed + (sideSign * 7919));
            float[] offsets = new float[path.Length];
            for (int i = 0; i < offsets.Length; i++)
                offsets[i] = ((float)random.NextDouble() * 2f - 1f) * edgeVariation;

            float distance = 0f;
            for (int i = 0; i < path.Length; i++)
            {
                Vector3 tangent = i == 0
                    ? (path[1] - path[0]).normalized
                    : i == path.Length - 1
                        ? (path[i] - path[i - 1]).normalized
                        : (path[i + 1] - path[i - 1]).normalized;

                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized * sideSign;
                if (i > 0) distance += Vector3.Distance(path[i - 1], path[i]);

                float halfRiver = riverWidth * 0.5f;
                float outerReach = bankWidth + offsets[i];
                float[] across = { halfRiver, halfRiver + outerReach * 0.52f, halfRiver + outerReach };
                float[] rise = { 0.05f, bankHeight, bankHeight * 0.35f };

                for (int p = 0; p < profilePoints; p++)
                {
                    int v = i * profilePoints + p;
                    vertices[v] = path[i] + side * across[p] + Vector3.up * rise[p];
                    uvs[v] = new Vector2(p * 0.5f, distance * 0.035f);
                }
            }

            int ti = 0;
            for (int i = 0; i < path.Length - 1; i++)
            {
                for (int p = 0; p < profilePoints - 1; p++)
                {
                    int a = i * profilePoints + p;
                    int b = a + 1;
                    int c = a + profilePoints;
                    int d = c + 1;

                    AddUpwardTriangle(vertices, triangles, ref ti, a, c, b);
                    AddUpwardTriangle(vertices, triangles, ref ti, b, c, d);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.indexFormat = vertexCount > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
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

        private void CreateBankObject(string objectName, Mesh mesh)
        {
            GameObject bank = new GameObject(objectName);
            bank.transform.SetParent(transform, false);
            MeshFilter filter = bank.AddComponent<MeshFilter>();
            MeshRenderer renderer = bank.AddComponent<MeshRenderer>();
            filter.sharedMesh = mesh;

            if (generateColliders)
            {
                MeshCollider collider = bank.AddComponent<MeshCollider>();
                collider.sharedMesh = mesh;
            }
        }

        private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                2f * p1 +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        private void ClearGenerated()
        {
            RemoveChild("Generated_Left_Bank");
            RemoveChild("Generated_Right_Bank");
            DestroyMesh(leftMesh);
            DestroyMesh(rightMesh);
            leftMesh = null;
            rightMesh = null;
        }

        private void RemoveChild(string childName)
        {
            Transform child = transform.Find(childName);
            if (child == null) return;

            if (Application.isPlaying) Destroy(child.gameObject);
            else DestroyImmediate(child.gameObject);
        }

        private static void DestroyMesh(Mesh mesh)
        {
            if (mesh == null) return;
            if (Application.isPlaying) Object.Destroy(mesh);
            else Object.DestroyImmediate(mesh);
        }
    }
}
