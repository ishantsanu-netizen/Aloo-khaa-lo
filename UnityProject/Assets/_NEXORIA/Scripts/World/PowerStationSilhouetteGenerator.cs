using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Creates a distant low-poly power-station silhouette: two cooling
    /// towers, a turbine-hall mass and simple exhaust stacks. Visual only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PowerStationSilhouetteGenerator : MonoBehaviour
    {
        [Header("Station Anchor (local space)")]
        [SerializeField] private Vector3 localPosition = new Vector3(-88f, 0f, 54f);
        [Range(0f, 360f)] [SerializeField] private float yaw = 28f;
        [Min(4f)] [SerializeField] private float towerHeight = 18f;
        [Min(3f)] [SerializeField] private float towerRadius = 4.2f;
        [Min(3f)] [SerializeField] private float hallWidth = 22f;
        [Min(3f)] [SerializeField] private float hallHeight = 8f;
        [Min(3f)] [SerializeField] private float hallDepth = 12f;
        [Range(6, 20)] [SerializeField] private int radialSegments = 10;
        [SerializeField] private Material sharedMaterial;
        [SerializeField] private bool generateCollider;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Power_Station_Silhouette") == null) Rebuild();
        }

        private void OnDestroy() { DestroyGeneratedMesh(); }

        [ContextMenu("Rebuild Power Station Silhouette")]
        public void Rebuild()
        {
            ClearGenerated();
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);

            AddBox(vertices, triangles, localPosition + rotation * new Vector3(0f, hallHeight * 0.5f, 0f),
                new Vector3(hallWidth, hallHeight, hallDepth), rotation);

            AddCoolingTower(vertices, triangles,
                localPosition + rotation * new Vector3(-hallWidth * 0.32f, 0f, hallDepth * 0.5f + towerRadius * 1.5f));
            AddCoolingTower(vertices, triangles,
                localPosition + rotation * new Vector3(hallWidth * 0.32f, 0f, hallDepth * 0.5f + towerRadius * 1.5f));

            AddBox(vertices, triangles,
                localPosition + rotation * new Vector3(hallWidth * 0.42f, hallHeight + 3.5f, -hallDepth * 0.25f),
                new Vector3(2.2f, 7f, 2.2f), rotation);

            generatedMesh = new Mesh { name = "Aurelis_Power_Station_Silhouette" };
            generatedMesh.indexFormat = vertices.Count > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            generatedMesh.SetVertices(vertices);
            generatedMesh.SetTriangles(triangles, 0);
            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            Transform root = new GameObject("Generated_Power_Station_Silhouette").transform;
            root.SetParent(transform, false);
            GameObject station = new GameObject("Combined_Power_Station_Mass");
            station.transform.SetParent(root, false);
            station.AddComponent<MeshFilter>().sharedMesh = generatedMesh;
            MeshRenderer renderer = station.AddComponent<MeshRenderer>();
            if (sharedMaterial != null) renderer.sharedMaterial = sharedMaterial;
            if (generateCollider) station.AddComponent<MeshCollider>().sharedMesh = generatedMesh;
        }

        private void AddCoolingTower(List<Vector3> vertices, List<int> triangles, Vector3 basePosition)
        {
            int sides = Mathf.Clamp(radialSegments, 6, 20);
            int start = vertices.Count;
            float[] radii = { towerRadius * 0.82f, towerRadius, towerRadius * 0.88f, towerRadius * 0.7f };
            float[] heights = { 0f, towerHeight * 0.28f, towerHeight * 0.68f, towerHeight };
            for (int ring = 0; ring < radii.Length; ring++)
            {
                for (int i = 0; i < sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    vertices.Add(basePosition + new Vector3(Mathf.Cos(angle) * radii[ring],
                        heights[ring], Mathf.Sin(angle) * radii[ring]));
                }
            }
            for (int ring = 0; ring < radii.Length - 1; ring++)
            {
                for (int i = 0; i < sides; i++)
                {
                    int next = (i + 1) % sides;
                    int a = start + ring * sides + i;
                    int b = start + ring * sides + next;
                    int c = a + sides;
                    int d = b + sides;
                    triangles.Add(a); triangles.Add(c); triangles.Add(b);
                    triangles.Add(b); triangles.Add(c); triangles.Add(d);
                }
            }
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
            Transform old = transform.Find("Generated_Power_Station_Silhouette");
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
