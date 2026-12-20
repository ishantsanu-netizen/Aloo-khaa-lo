using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Creates a few static, non-interactive industrial barricade clusters.
    /// All pieces are combined into one mesh; no gameplay hazard is implied.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IndustrialBarricadeClusterGenerator : MonoBehaviour
    {
        [System.Serializable]
        private sealed class Cluster
        {
            public string label = "Barricade Cluster";
            public Vector3 localPosition;
            [Range(0f, 360f)] public float yaw;
            [Min(1)] public int barrierCount = 3;
            [Min(1.2f)] public float spacing = 2.4f;
            public bool addSideBlocks = true;
        }

        [SerializeField] private Cluster[] clusters =
        {
            new Cluster { label = "River Route Shoulder", localPosition = new Vector3(-171f, 1.5f, -9f), yaw = 24f, barrierCount = 3 },
            new Cluster { label = "Outer Boundary Bend", localPosition = new Vector3(-181f, 1.5f, 17f), yaw = 48f, barrierCount = 2 },
            new Cluster { label = "Checkpoint Approach", localPosition = new Vector3(-158f, 1.5f, 12f), yaw = 8f, barrierCount = 2 }
        };

        [Header("Dimensions")]
        [Min(0.5f)] [SerializeField] private float barrierWidth = 1.8f;
        [Min(0.4f)] [SerializeField] private float barrierHeight = 1.25f;
        [Min(0.35f)] [SerializeField] private float barrierDepth = 0.55f;
        [Min(0.15f)] [SerializeField] private float footWidth = 2.1f;
        [Min(0.15f)] [SerializeField] private float footHeight = 0.28f;
        [SerializeField] private Material sharedMaterial;
        [SerializeField] private bool generateCollider;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Industrial_Barricades") == null) Rebuild();
        }

        private void OnDestroy() { DestroyGeneratedMesh(); }

        [ContextMenu("Rebuild Industrial Barricade Clusters")]
        public void Rebuild()
        {
            ClearGenerated();
            if (clusters == null || clusters.Length == 0) return;

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            foreach (Cluster cluster in clusters)
            {
                if (cluster == null) continue;
                Quaternion rotation = Quaternion.Euler(0f, cluster.yaw, 0f);
                int count = Mathf.Max(1, cluster.barrierCount);
                for (int i = 0; i < count; i++)
                {
                    Vector3 offset = rotation * Vector3.right * ((i - (count - 1) * 0.5f) * cluster.spacing);
                    Vector3 centre = cluster.localPosition + offset;
                    AddBox(vertices, triangles, centre + Vector3.up * (barrierHeight * 0.5f),
                        new Vector3(barrierWidth, barrierHeight, barrierDepth), rotation);
                    AddBox(vertices, triangles, centre + Vector3.up * footHeight * 0.5f,
                        new Vector3(footWidth, footHeight, barrierDepth * 1.45f), rotation);

                    if (cluster.addSideBlocks)
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            Vector3 cap = centre + rotation * Vector3.right * (side * barrierWidth * 0.42f)
                                + Vector3.up * (barrierHeight * 0.72f);
                            AddBox(vertices, triangles, cap,
                                new Vector3(0.18f, barrierHeight * 0.56f, barrierDepth * 1.1f), rotation);
                        }
                    }
                }
            }

            if (vertices.Count == 0) return;
            generatedMesh = new Mesh { name = "Aurelis_Industrial_Barricades" };
            generatedMesh.indexFormat = vertices.Count > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            generatedMesh.SetVertices(vertices);
            generatedMesh.SetTriangles(triangles, 0);
            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            Transform root = new GameObject("Generated_Industrial_Barricades").transform;
            root.SetParent(transform, false);
            GameObject combined = new GameObject("Combined_Barricade_Geometry");
            combined.transform.SetParent(root, false);
            combined.AddComponent<MeshFilter>().sharedMesh = generatedMesh;
            MeshRenderer renderer = combined.AddComponent<MeshRenderer>();
            if (sharedMaterial != null) renderer.sharedMaterial = sharedMaterial;
            if (generateCollider)
                combined.AddComponent<MeshCollider>().sharedMesh = generatedMesh;
        }

        private static void AddBox(List<Vector3> vertices, List<int> triangles,
            Vector3 centre, Vector3 size, Quaternion rotation)
        {
            int start = vertices.Count;
            Vector3 h = size * 0.5f;
            Vector3[] c =
            {
                new Vector3(-h.x,-h.y,-h.z), new Vector3(h.x,-h.y,-h.z),
                new Vector3(h.x,-h.y,h.z), new Vector3(-h.x,-h.y,h.z),
                new Vector3(-h.x,h.y,-h.z), new Vector3(h.x,h.y,-h.z),
                new Vector3(h.x,h.y,h.z), new Vector3(-h.x,h.y,h.z)
            };
            for (int i = 0; i < c.Length; i++) vertices.Add(centre + rotation * c[i]);
            int[] f = { 0,1,2,0,2,3, 4,6,5,4,7,6, 0,4,5,0,5,1,
                        1,5,6,1,6,2, 2,6,7,2,7,3, 3,7,4,3,4,0 };
            for (int i = 0; i < f.Length; i++) triangles.Add(start + f[i]);
        }

        private void ClearGenerated()
        {
            Transform old = transform.Find("Generated_Industrial_Barricades");
            if (old != null)
            {
                if (Application.isPlaying) Destroy(old.gameObject);
                else DestroyImmediate(old.gameObject);
            }
            DestroyGeneratedMesh();
        }

        private void DestroyGeneratedMesh()
        {
            if (generatedMesh == null) return;
            if (Application.isPlaying) Destroy(generatedMesh);
            else DestroyImmediate(generatedMesh);
            generatedMesh = null;
        }
    }
}
