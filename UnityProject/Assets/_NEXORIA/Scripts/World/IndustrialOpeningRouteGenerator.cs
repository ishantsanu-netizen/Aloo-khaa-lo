using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Builds a low-poly walkable route corridor from the river crossing
    /// toward the first Industrial Frontier exploration area.
    /// Control points are authored in this component's local space.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IndustrialOpeningRouteGenerator : MonoBehaviour
    {
        [Header("Route Centreline (local space)")]
        [SerializeField] private Vector3[] controlPoints =
        {
            new Vector3(-54f, -1.5f, 0f),
            new Vector3(-78f, -1f, 5f),
            new Vector3(-104f, 0f, 13f),
            new Vector3(-130f, 1f, 8f),
            new Vector3(-154f, 1.5f, -5f)
        };

        [Header("Route Shape")]
        [Min(3f)] [SerializeField] private float routeWidth = 7f;
        [Min(0f)] [SerializeField] private float shoulderWidth = 2f;
        [Range(2, 24)] [SerializeField] private int subdivisionsPerSegment = 8;
        [Min(0f)] [SerializeField] private float edgeVariation = 0.35f;
        [Min(0f)] [SerializeField] private float centreCrown = 0.12f;

        [Header("Route Markers")]
        [SerializeField] private bool addEdgeMarkers = true;
        [Min(2f)] [SerializeField] private float markerSpacing = 12f;
        [Min(0.2f)] [SerializeField] private float markerSize = 0.45f;
        [Min(0.2f)] [SerializeField] private float markerHeight = 0.9f;

        [Header("Determinism and Collision")]
        [SerializeField] private int seed = 404;
        [SerializeField] private bool generateCollider = false;

        private readonly List<Mesh> generatedMeshes = new List<Mesh>();

        private void Awake()
        {
            if (transform.Find("Generated_Industrial_Opening_Route") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyGeneratedMeshes();
        }

        [ContextMenu("Rebuild Industrial Opening Route")]
        public void Rebuild()
        {
            ClearGenerated();

            if (controlPoints == null || controlPoints.Length < 2)
            {
                Debug.LogWarning("IndustrialOpeningRouteGenerator needs at least two control points.", this);
                return;
            }

            Vector3[] path = BuildPath();
            if (path.Length < 2) return;

            Transform root = new GameObject("Generated_Industrial_Opening_Route").transform;
            root.SetParent(transform, false);

            Mesh routeMesh = BuildRouteMesh(path);
            generatedMeshes.Add(routeMesh);

            GameObject route = new GameObject("Route_Surface");
            route.transform.SetParent(root, false);
            MeshFilter filter = route.AddComponent<MeshFilter>();
            route.AddComponent<MeshRenderer>();
            filter.sharedMesh = routeMesh;

            if (generateCollider)
            {
                MeshCollider collider = route.AddComponent<MeshCollider>();
                collider.sharedMesh = routeMesh;
            }

            if (addEdgeMarkers)
                BuildEdgeMarkers(root, path);
        }

        private Vector3[] BuildPath()
        {
            int segments = controlPoints.Length - 1;
            int count = segments * subdivisionsPerSegment + 1;
            Vector3[] path = new Vector3[count];
            int index = 0;

            for (int segment = 0; segment < segments; segment++)
            {
                Vector3 p0 = controlPoints[Mathf.Max(0, segment - 1)];
                Vector3 p1 = controlPoints[segment];
                Vector3 p2 = controlPoints[segment + 1];
                Vector3 p3 = controlPoints[Mathf.Min(controlPoints.Length - 1, segment + 2)];

                for (int step = 0; step < subdivisionsPerSegment; step++)
                {
                    float t = step / (float)subdivisionsPerSegment;
                    path[index++] = CatmullRom(p0, p1, p2, p3, t);
                }
            }

            path[index] = controlPoints[controlPoints.Length - 1];
            return path;
        }

        private Mesh BuildRouteMesh(Vector3[] path)
        {
            int columns = 5;
            int vertexCount = path.Length * columns;
            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];
            int[] triangles = new int[(path.Length - 1) * (columns - 1) * 6];

            System.Random random = new System.Random(seed);
            float[] noise = new float[path.Length];
            for (int i = 0; i < noise.Length; i++)
                noise[i] = ((float)random.NextDouble() * 2f - 1f) * edgeVariation;

            float distance = 0f;
            for (int i = 0; i < path.Length; i++)
            {
                Vector3 tangent = i == 0
                    ? (path[1] - path[0]).normalized
                    : i == path.Length - 1
                        ? (path[i] - path[i - 1]).normalized
                        : (path[i + 1] - path[i - 1]).normalized;

                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
                if (i > 0) distance += Vector3.Distance(path[i - 1], path[i]);

                float halfRoute = routeWidth * 0.5f;
                float halfTotal = halfRoute + shoulderWidth;
                float[] across =
                {
                    -halfTotal + noise[i],
                    -halfRoute,
                    0f,
                    halfRoute,
                    halfTotal + noise[i]
                };

                for (int column = 0; column < columns; column++)
                {
                    int vertex = i * columns + column;
                    float normalizedAcross = across[column] / Mathf.Max(0.01f, halfRoute);
                    float crown = centreCrown * (1f - Mathf.Clamp01(Mathf.Abs(normalizedAcross)));
                    vertices[vertex] = path[i] + side * across[column] + Vector3.up * crown;
                    uvs[vertex] = new Vector2(column / (float)(columns - 1), distance * 0.08f);
                }
            }

            int triangle = 0;
            for (int row = 0; row < path.Length - 1; row++)
            {
                for (int column = 0; column < columns - 1; column++)
                {
                    int a = row * columns + column;
                    int b = a + 1;
                    int c = a + columns;
                    int d = c + 1;
                    AddUpwardTriangle(vertices, triangles, ref triangle, a, b, c);
                    AddUpwardTriangle(vertices, triangles, ref triangle, b, d, c);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Aurelis_Industrial_Opening_Route";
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

        private void BuildEdgeMarkers(Transform root, Vector3[] path)
        {
            float accumulated = 0f;
            float nextMarker = markerSpacing * 0.5f;

            for (int i = 1; i < path.Length - 1; i++)
            {
                accumulated += Vector3.Distance(path[i - 1], path[i]);
                if (accumulated < nextMarker) continue;

                Vector3 tangent = (path[i + 1] - path[i - 1]).normalized;
                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
                CreateMarker(root, path[i] + side * (routeWidth * 0.5f + shoulderWidth * 0.5f));
                CreateMarker(root, path[i] - side * (routeWidth * 0.5f + shoulderWidth * 0.5f));
                nextMarker += markerSpacing;
            }
        }

        private void CreateMarker(Transform root, Vector3 position)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "Route_Edge_Marker";
            marker.transform.SetParent(root, false);
            marker.transform.localPosition = position + Vector3.up * (markerHeight * 0.5f);
            marker.transform.localScale = new Vector3(markerSize, markerHeight, markerSize);

            Collider markerCollider = marker.GetComponent<Collider>();
            if (markerCollider != null) markerCollider.enabled = false;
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
            Transform existing = transform.Find("Generated_Industrial_Opening_Route");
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