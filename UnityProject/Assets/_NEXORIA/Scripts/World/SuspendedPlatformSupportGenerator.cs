using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Builds a compact suspended industrial platform silhouette with
    /// structural pylons and braces. Visual graybox only; no traversal logic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SuspendedPlatformSupportGenerator : MonoBehaviour
    {
        [Header("Platform Anchor (local space)")]
        [SerializeField] private Vector3 localPosition = new Vector3(-118f, 16f, 34f);
        [Range(0f, 360f)] [SerializeField] private float yaw = 18f;
        [Min(8f)] [SerializeField] private float deckLength = 20f;
        [Min(6f)] [SerializeField] private float deckWidth = 10f;
        [Min(0.5f)] [SerializeField] private float deckThickness = 1.1f;
        [Min(4f)] [SerializeField] private float supportHeight = 16f;
        [Min(0.35f)] [SerializeField] private float supportWidth = 0.9f;
        [SerializeField] private Material sharedMaterial;
        [SerializeField] private bool generateCollider;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Suspended_Platform_Support") == null) Rebuild();
        }

        private void OnDestroy() { DestroyGeneratedMesh(); }

        [ContextMenu("Rebuild Suspended Platform Support")]
        public void Rebuild()
        {
            ClearGenerated();
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);

            AddBox(vertices, triangles, localPosition,
                new Vector3(deckLength, deckThickness, deckWidth), rotation);

            float x = deckLength * 0.38f;
            float z = deckWidth * 0.38f;
            Vector3[] corners =
            {
                new Vector3(-x, -supportHeight * 0.5f, -z),
                new Vector3(-x, -supportHeight * 0.5f, z),
                new Vector3(x, -supportHeight * 0.5f, -z),
                new Vector3(x, -supportHeight * 0.5f, z)
            };

            foreach (Vector3 offset in corners)
            {
                Vector3 centre = localPosition + rotation * offset;
                AddBox(vertices, triangles, centre,
                    new Vector3(supportWidth, supportHeight, supportWidth), rotation);
                AddBox(vertices, triangles,
                    centre + rotation * new Vector3(0f, supportHeight * 0.25f, 0f),
                    new Vector3(supportWidth * 2.8f, supportWidth * 0.7f, supportWidth * 0.7f), rotation);
            }

            // Two broad underside braces suggest engineered suspension.
            AddBox(vertices, triangles,
                localPosition + rotation * new Vector3(0f, -supportHeight * 0.28f, 0f),
                new Vector3(deckLength * 0.82f, supportWidth * 0.55f, supportWidth * 0.55f), rotation);
            AddBox(vertices, triangles,
                localPosition + rotation * new Vector3(0f, -supportHeight * 0.28f, 0f),
                new Vector3(supportWidth * 0.55f, supportWidth * 0.55f, deckWidth * 0.82f), rotation);

            generatedMesh = new Mesh { name = "Aurelis_Suspended_Platform_Support" };
            generatedMesh.SetVertices(vertices);
            generatedMesh.SetTriangles(triangles, 0);
            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            Transform root = new GameObject("Generated_Suspended_Platform_Support").transform;
            root.SetParent(transform, false);
            GameObject structure = new GameObject("Combined_Platform_Structure");
            structure.transform.SetParent(root, false);
            structure.AddComponent<MeshFilter>().sharedMesh = generatedMesh;
            MeshRenderer renderer = structure.AddComponent<MeshRenderer>();
            if (sharedMaterial != null) renderer.sharedMaterial = sharedMaterial;
            if (generateCollider) structure.AddComponent<MeshCollider>().sharedMesh = generatedMesh;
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
            Transform old = transform.Find("Generated_Suspended_Platform_Support");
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
