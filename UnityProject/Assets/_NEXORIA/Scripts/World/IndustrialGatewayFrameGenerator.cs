using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Generates a static open industrial gateway frame. The central span
    /// stays unobstructed; this is a visual landmark, not an operating gate.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IndustrialGatewayFrameGenerator : MonoBehaviour
    {
        [Header("Gateway Anchor (local space)")]
        [SerializeField] private Vector3 localPosition = new Vector3(-151f, 1.5f, 15f);
        [Range(0f, 360f)] [SerializeField] private float yaw = 12f;
        [Min(4f)] [SerializeField] private float openingWidth = 8f;
        [Min(3f)] [SerializeField] private float frameHeight = 7f;
        [Min(0.35f)] [SerializeField] private float beamDepth = 0.8f;
        [Min(0.35f)] [SerializeField] private float postWidth = 0.9f;
        [Min(0.2f)] [SerializeField] private float crownHeight = 1.2f;
        [SerializeField] private Material sharedMaterial;
        [SerializeField] private bool generateCollider;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Industrial_Gateway") == null) Rebuild();
        }

        private void OnDestroy() { DestroyGeneratedMesh(); }

        [ContextMenu("Rebuild Industrial Gateway Frame")]
        public void Rebuild()
        {
            ClearGenerated();
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            float half = openingWidth * 0.5f;

            AddBox(vertices, triangles, localPosition + rotation * Vector3.left * (half + postWidth * 0.5f)
                + Vector3.up * (frameHeight * 0.5f),
                new Vector3(postWidth, frameHeight, beamDepth), rotation);
            AddBox(vertices, triangles, localPosition + rotation * Vector3.right * (half + postWidth * 0.5f)
                + Vector3.up * (frameHeight * 0.5f),
                new Vector3(postWidth, frameHeight, beamDepth), rotation);

            AddBox(vertices, triangles, localPosition + Vector3.up * (frameHeight - beamDepth * 0.5f),
                new Vector3(openingWidth + postWidth * 2f, beamDepth, beamDepth), rotation);

            AddBox(vertices, triangles, localPosition + Vector3.up * (frameHeight + crownHeight * 0.5f),
                new Vector3(openingWidth * 0.72f, crownHeight, beamDepth * 0.82f), rotation);

            AddBox(vertices, triangles, localPosition + Vector3.up * (frameHeight + crownHeight + 0.12f),
                new Vector3(openingWidth * 0.82f, 0.24f, beamDepth), rotation);

            generatedMesh = new Mesh { name = "Aurelis_Industrial_Gateway_Frame" };
            generatedMesh.SetVertices(vertices);
            generatedMesh.SetTriangles(triangles, 0);
            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            Transform root = new GameObject("Generated_Industrial_Gateway").transform;
            root.SetParent(transform, false);
            GameObject frame = new GameObject("Open_Gateway_Frame");
            frame.transform.SetParent(root, false);
            frame.AddComponent<MeshFilter>().sharedMesh = generatedMesh;
            MeshRenderer renderer = frame.AddComponent<MeshRenderer>();
            if (sharedMaterial != null) renderer.sharedMaterial = sharedMaterial;
            if (generateCollider) frame.AddComponent<MeshCollider>().sharedMesh = generatedMesh;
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
            Transform old = transform.Find("Generated_Industrial_Gateway");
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
