using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Builds a lightweight visual perimeter language from editable fence runs.
    /// Gaps are intentionally left open for player routes; this is scenery,
    /// not a security or collision system.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IndustrialPerimeterGenerator : MonoBehaviour
    {
        [System.Serializable]
        private sealed class FenceRun
        {
            public string label = "Perimeter Run";
            public Vector3 start;
            public Vector3 end = new Vector3(18f, 0f, 0f);
            [Range(0f, 1f)] public float openingStart = 0.42f;
            [Range(0f, 1f)] public float openingEnd = 0.58f;
            public bool leaveOpening = true;
        }

        [Header("Perimeter Layout (local space)")]
        [SerializeField] private FenceRun[] runs =
        {
            new FenceRun
            {
                label = "River-side Boundary",
                start = new Vector3(-185f, 1.5f, -12f),
                end = new Vector3(-160f, 1.5f, -18f),
                openingStart = 0.38f,
                openingEnd = 0.55f
            },
            new FenceRun
            {
                label = "Outer Industrial Boundary",
                start = new Vector3(-184f, 1.5f, 8f),
                end = new Vector3(-162f, 1.5f, 28f),
                openingStart = 0.52f,
                openingEnd = 0.68f
            }
        };

        [Header("Fence Dimensions")]
        [Min(1f)] [SerializeField] private float fenceHeight = 3.2f;
        [Min(0.08f)] [SerializeField] private float postWidth = 0.32f;
        [Min(0.06f)] [SerializeField] private float railThickness = 0.16f;
        [Min(0.06f)] [SerializeField] private float slatWidth = 0.12f;
        [Min(0.5f)] [SerializeField] private float sectionLength = 3f;
        [Min(0.5f)] [SerializeField] private float slatSpacing = 0.85f;
        [Min(0.1f)] [SerializeField] private float baseClearance = 0.12f;

        [Header("Rendering and Collision")]
        [SerializeField] private Material sharedMaterial;
        [SerializeField] private bool generateCollider = false;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Industrial_Perimeter") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyGeneratedMesh();
        }

        [ContextMenu("Rebuild Industrial Perimeter")]
        public void Rebuild()
        {
            ClearGenerated();

            if (runs == null || runs.Length == 0)
            {
                Debug.LogWarning("IndustrialPerimeterGenerator has no fence runs.", this);
                return;
            }

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            foreach (FenceRun run in runs)
            {
                if (run == null) continue;
                BuildRun(vertices, triangles, run);
            }

            if (vertices.Count == 0) return;

            generatedMesh = new Mesh();
            generatedMesh.name = "Aurelis_Industrial_Perimeter";
            generatedMesh.indexFormat = vertices.Count > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            generatedMesh.SetVertices(vertices);
            generatedMesh.SetTriangles(triangles, 0);
            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            Transform root = new GameObject("Generated_Industrial_Perimeter").transform;
            root.SetParent(transform, false);

            GameObject combined = new GameObject("Combined_Perimeter_Geometry");
            combined.transform.SetParent(root, false);
            MeshFilter filter = combined.AddComponent<MeshFilter>();
            MeshRenderer renderer = combined.AddComponent<MeshRenderer>();
            filter.sharedMesh = generatedMesh;
            if (sharedMaterial != null) renderer.sharedMaterial = sharedMaterial;

            if (generateCollider)
            {
                MeshCollider meshCollider = combined.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = generatedMesh;
            }
        }

        private void BuildRun(
            List<Vector3> vertices, List<int> triangles, FenceRun run)
        {
            Vector3 delta = run.end - run.start;
            delta.y = 0f;
            float length = delta.magnitude;
            if (length < 0.5f) return;

            Vector3 direction = delta / length;
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
            int sections = Mathf.Max(1, Mathf.CeilToInt(length / sectionLength));
            float step = length / sections;
            float openingA = Mathf.Clamp01(Mathf.Min(run.openingStart, run.openingEnd));
            float openingB = Mathf.Clamp01(Mathf.Max(run.openingStart, run.openingEnd));
            bool hasOpening = run.leaveOpening && openingB - openingA > 0.015f;

            // Posts are placed at each section boundary, except those inside
            // the intentional route opening. The nearest section posts frame the gap.
            for (int i = 0; i <= sections; i++)
            {
                float t = i / (float)sections;
                if (hasOpening && t > openingA + 0.0001f && t < openingB - 0.0001f)
                    continue;

                Vector3 point = Vector3.Lerp(run.start, run.end, t);
                AddBox(vertices, triangles,
                    point + Vector3.up * (fenceHeight * 0.5f),
                    new Vector3(postWidth, fenceHeight, postWidth), rotation);
            }

            for (int i = 0; i < sections; i++)
            {
                float t0 = i / (float)sections;
                float t1 = (i + 1) / (float)sections;
                float middle = (t0 + t1) * 0.5f;
                if (hasOpening && middle >= openingA && middle <= openingB)
                    continue;

                Vector3 p0 = Vector3.Lerp(run.start, run.end, t0);
                Vector3 p1 = Vector3.Lerp(run.start, run.end, t1);
                Vector3 centre = (p0 + p1) * 0.5f;
                float span = Vector3.Distance(p0, p1) - postWidth;
                if (span <= 0.1f) continue;

                float railY = fenceHeight - railThickness * 0.5f;
                AddBox(vertices, triangles,
                    centre + Vector3.up * railY,
                    new Vector3(railThickness, railThickness, span), rotation);

                float lowerRailY = baseClearance + railThickness * 0.5f;
                AddBox(vertices, triangles,
                    centre + Vector3.up * lowerRailY,
                    new Vector3(railThickness, railThickness, span), rotation);

                int slats = Mathf.Max(1, Mathf.FloorToInt(span / slatSpacing));
                for (int s = 0; s <= slats; s++)
                {
                    float localT = (s + 0.5f) / (slats + 1f);
                    Vector3 slatPosition = Vector3.Lerp(p0, p1, localT);
                    AddBox(vertices, triangles,
                        slatPosition + Vector3.up * (fenceHeight * 0.5f),
                        new Vector3(slatWidth, fenceHeight - baseClearance, slatWidth),
                        rotation);
                }
            }
        }

        private static void AddBox(
            List<Vector3> vertices, List<int> triangles,
            Vector3 centre, Vector3 size, Quaternion rotation)
        {
            int start = vertices.Count;
            Vector3 half = size * 0.5f;

            Vector3[] corners =
            {
                new Vector3(-half.x, -half.y, -half.z),
                new Vector3( half.x, -half.y, -half.z),
                new Vector3( half.x, -half.y,  half.z),
                new Vector3(-half.x, -half.y,  half.z),
                new Vector3(-half.x,  half.y, -half.z),
                new Vector3( half.x,  half.y, -half.z),
                new Vector3( half.x,  half.y,  half.z),
                new Vector3(-half.x,  half.y,  half.z)
            };

            for (int i = 0; i < corners.Length; i++)
                vertices.Add(centre + rotation * corners[i]);

            int[] faces =
            {
                0, 1, 2, 0, 2, 3,
                4, 6, 5, 4, 7, 6,
                0, 4, 5, 0, 5, 1,
                1, 5, 6, 1, 6, 2,
                2, 6, 7, 2, 7, 3,
                3, 7, 4, 3, 4, 0
            };

            for (int i = 0; i < faces.Length; i++)
                triangles.Add(start + faces[i]);
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_Industrial_Perimeter");
            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing.gameObject);
                else DestroyImmediate(existing.gameObject);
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
