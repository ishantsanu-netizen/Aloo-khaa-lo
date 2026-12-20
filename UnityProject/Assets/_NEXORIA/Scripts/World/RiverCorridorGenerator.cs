using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Builds a simple, editable river surface mesh for the Aurelis graybox.
    /// The route is authored with local-space control points in the Inspector.
    /// This is a visual blockout surface, not a fluid simulation.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RiverCorridorGenerator : MonoBehaviour
    {
        [Header("River Route (Local Space)")]
        [SerializeField] private Vector3[] controlPoints =
        {
            new Vector3(-190f, 1f, -95f),
            new Vector3(-105f, 1f, -35f),
            new Vector3(-15f, 1f, 5f),
            new Vector3(80f, 1f, 65f),
            new Vector3(185f, 1f, 115f)
        };

        [Header("Shape")]
        [Min(4f)] [SerializeField] private float riverWidth = 24f;
        [Range(2, 24)] [SerializeField] private int subdivisionsPerSegment = 8;
        [Min(0f)] [SerializeField] private float widthVariation = 3f;

        [Header("Determinism")]
        [SerializeField] private int seed = 404;

        [Header("Collision")]
        [SerializeField] private bool generateCollider = false;

        private Mesh generatedMesh;
        private GameObject generatedSurface;

        private void Awake()
        {
            if (transform.Find("Generated_River_Surface") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            ClearGenerated();
        }

        [ContextMenu("Rebuild River Corridor")]
        public void Rebuild()
        {
            ClearGenerated();

            if (controlPoints == null || controlPoints.Length < 2)
            {
                Debug.LogWarning("RiverCorridorGenerator needs at least two control points.", this);
                return;
            }

            Vector3[] path = BuildPath();
            if (path.Length < 2) return;

            generatedSurface = new GameObject("Generated_River_Surface");
            generatedSurface.transform.SetParent(transform, false);

            MeshFilter filter = generatedSurface.AddComponent<MeshFilter>();
            MeshRenderer renderer = generatedSurface.AddComponent<MeshRenderer>();

            generatedMesh = BuildRiverMesh(path);
            generatedMesh.name = "Aurelis_River_Corridor";
            filter.sharedMesh = generatedMesh;

            if (generateCollider)
            {
                MeshCollider collider = generatedSurface.AddComponent<MeshCollider>();
                collider.sharedMesh = generatedMesh;
            }

            // Assign a shared water-graybox material to the generated renderer
            // from the scene or prefab workflow. No material instances are made.
        }

        private Vector3[] BuildPath()
        {
            int segmentCount = controlPoints.Length - 1;
            int pointCount = segmentCount * subdivisionsPerSegment + 1;
            Vector3[] result = new Vector3[pointCount];
            int writeIndex = 0;

            for (int segment = 0; segment < segmentCount; segment++)
            {
                Vector3 p0 = controlPoints[Mathf.Max(0, segment - 1)];
                Vector3 p1 = controlPoints[segment];
                Vector3 p2 = controlPoints[segment + 1];
                Vector3 p3 = controlPoints[Mathf.Min(controlPoints.Length - 1, segment + 2)];

                for (int step = 0; step < subdivisionsPerSegment; step++)
                {
                    float t = step / (float)subdivisionsPerSegment;
                    result[writeIndex++] = CatmullRom(p0, p1, p2, p3, t);
                }
            }

            result[writeIndex] = controlPoints[controlPoints.Length - 1];
            return result;
        }

        private Mesh BuildRiverMesh(Vector3[] path)
        {
            int vertexCount = path.Length * 2;
            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];
            int[] triangles = new int[(path.Length - 1) * 6];

            float distanceAlong = 0f;
            System.Random random = new System.Random(seed);
            float[] widthOffsets = new float[path.Length];

            for (int i = 0; i < widthOffsets.Length; i++)
                widthOffsets[i] = ((float)random.NextDouble() * 2f - 1f) * widthVariation;

            for (int i = 0; i < path.Length; i++)
            {
                Vector3 forward;
                if (i == 0)
                    forward = (path[1] - path[0]).normalized;
                else if (i == path.Length - 1)
                    forward = (path[i] - path[i - 1]).normalized;
                else
                    forward = (path[i + 1] - path[i - 1]).normalized;

                Vector3 side = Vector3.Cross(Vector3.up, forward).normalized;
                float halfWidth = Mathf.Max(2f, riverWidth * 0.5f + widthOffsets[i]);

                if (i > 0)
                    distanceAlong += Vector3.Distance(path[i - 1], path[i]);

                int left = i * 2;
                int right = left + 1;
                vertices[left] = path[i] - side * halfWidth;
                vertices[right] = path[i] + side * halfWidth;

                uvs[left] = new Vector2(0f, distanceAlong * 0.04f);
                uvs[right] = new Vector2(1f, distanceAlong * 0.04f);
            }

            int triangleIndex = 0;
            for (int i = 0; i < path.Length - 1; i++)
            {
                int a = i * 2;
                int b = a + 1;
                int c = a + 2;
                int d = a + 3;

                // Winding produces upward-facing triangles for the XZ river plane.
                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = d;
            }

            Mesh mesh = new Mesh();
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

        private static Vector3 CatmullRom(
            Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;

            return 0.5f * (
                (2f * p1)
                + (-p0 + p2) * t
                + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_River_Surface");
            if (existing != null)
            {
                if (Application.isPlaying)
                    Destroy(existing.gameObject);
                else
                    DestroyImmediate(existing.gameObject);
            }

            if (generatedMesh != null)
            {
                if (Application.isPlaying)
                    Destroy(generatedMesh);
                else
                    DestroyImmediate(generatedMesh);
            }

            generatedSurface = null;
            generatedMesh = null;
        }
    }
}
