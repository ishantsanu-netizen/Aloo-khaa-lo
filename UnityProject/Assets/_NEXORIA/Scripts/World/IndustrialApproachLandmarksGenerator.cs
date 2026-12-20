using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Creates a lightweight, visual-only landmark chain for the first
    /// Industrial Frontier approach. Geometry is combined into one mesh.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IndustrialApproachLandmarksGenerator : MonoBehaviour
    {
        [System.Serializable]
        private sealed class Landmark
        {
            public string label = "Approach Landmark";
            public Vector3 localPosition;
            [Range(0f, 360f)] public float yaw;
            [Min(2f)] public float mastHeight = 5f;
            [Min(0.5f)] public float signWidth = 2.4f;
            public bool addDirectionChevron = true;
        }

        [Header("Landmark Chain (local space)")]
        [SerializeField] private Landmark[] landmarks =
        {
            new Landmark
            {
                label = "River Approach Beacon",
                localPosition = new Vector3(-165f, 1.5f, -6f),
                yaw = 18f,
                mastHeight = 4.5f,
                signWidth = 2.2f
            },
            new Landmark
            {
                label = "Industrial Checkpoint Marker",
                localPosition = new Vector3(-176f, 2f, 3f),
                yaw = 42f,
                mastHeight = 5.5f,
                signWidth = 2.8f
            },
            new Landmark
            {
                label = "Frontier Sector Marker",
                localPosition = new Vector3(-166f, 2f, 18f),
                yaw = 330f,
                mastHeight = 6f,
                signWidth = 3.2f
            }
        };

        [Header("Shared Shape")]
        [Min(0.4f)] [SerializeField] private float baseWidth = 1.8f;
        [Min(0.2f)] [SerializeField] private float baseHeight = 0.55f;
        [Min(0.08f)] [SerializeField] private float mastWidth = 0.28f;
        [Min(0.15f)] [SerializeField] private float signHeight = 0.75f;
        [Min(0.1f)] [SerializeField] private float beaconSize = 0.65f;
        [SerializeField] private Material sharedMaterial;
        [SerializeField] private bool generateCollider = false;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Industrial_Approach_Landmarks") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyGeneratedMesh();
        }

        [ContextMenu("Rebuild Industrial Approach Landmarks")]
        public void Rebuild()
        {
            ClearGenerated();

            if (landmarks == null || landmarks.Length == 0)
            {
                Debug.LogWarning("IndustrialApproachLandmarksGenerator has no landmark anchors.", this);
                return;
            }

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            for (int i = 0; i < landmarks.Length; i++)
            {
                Landmark landmark = landmarks[i];
                if (landmark == null) continue;
                AddLandmarkGeometry(vertices, triangles, landmark);
            }

            if (vertices.Count == 0) return;

            generatedMesh = new Mesh();
            generatedMesh.name = "Aurelis_Industrial_Approach_Landmarks";
            generatedMesh.indexFormat = vertices.Count > 65535
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            generatedMesh.SetVertices(vertices);
            generatedMesh.SetTriangles(triangles, 0);
            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            Transform root = new GameObject("Generated_Industrial_Approach_Landmarks").transform;
            root.SetParent(transform, false);

            GameObject combined = new GameObject("Combined_Landmark_Geometry");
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

        private void AddLandmarkGeometry(
            List<Vector3> vertices, List<int> triangles, Landmark landmark)
        {
            Vector3 origin = landmark.localPosition;
            float yaw = landmark.yaw;
            float mastHeight = Mathf.Max(2f, landmark.mastHeight);
            float signWidth = Mathf.Max(0.5f, landmark.signWidth);

            AddBox(vertices, triangles, origin + Vector3.up * (baseHeight * 0.5f),
                new Vector3(baseWidth, baseHeight, baseWidth), yaw);

            AddBox(vertices, triangles, origin + Vector3.up * (baseHeight + mastHeight * 0.5f),
                new Vector3(mastWidth, mastHeight, mastWidth), yaw);

            float signY = baseHeight + mastHeight * 0.68f;
            AddBox(vertices, triangles, origin + Vector3.up * signY,
                new Vector3(signWidth, signHeight, 0.22f), yaw);

            float beaconY = baseHeight + mastHeight + beaconSize * 0.5f;
            AddBox(vertices, triangles, origin + Vector3.up * beaconY,
                new Vector3(beaconSize, beaconSize, beaconSize), yaw);

            // Short top cap and two restrained side brackets give the post
            // an industrial silhouette without adding separate GameObjects.
            AddBox(vertices, triangles,
                origin + Vector3.up * (baseHeight + mastHeight + 0.12f),
                new Vector3(beaconSize * 1.45f, 0.16f, beaconSize * 1.45f), yaw);

            if (landmark.addDirectionChevron)
            {
                Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                Vector3 side = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
                Vector3 arrowCentre = origin + Vector3.up * signY
                    + forward * 0.17f + side * (signWidth * 0.22f);

                AddBox(vertices, triangles, arrowCentre,
                    new Vector3(0.12f, signHeight * 0.62f, 0.12f), yaw);

                AddBox(vertices, triangles,
                    arrowCentre + side * 0.18f + Vector3.up * 0.06f,
                    new Vector3(0.12f, 0.12f, 0.12f), yaw);
                AddBox(vertices, triangles,
                    arrowCentre - side * 0.18f + Vector3.up * 0.06f,
                    new Vector3(0.12f, 0.12f, 0.12f), yaw);
            }
        }

        private static void AddBox(
            List<Vector3> vertices, List<int> triangles,
            Vector3 centre, Vector3 size, float yaw)
        {
            int start = vertices.Count;
            Vector3 half = size * 0.5f;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);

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
                0, 2, 1, 0, 3, 2,
                4, 5, 6, 4, 6, 7,
                0, 1, 5, 0, 5, 4,
                1, 2, 6, 1, 6, 5,
                2, 3, 7, 2, 7, 6,
                3, 0, 4, 3, 4, 7
            };

            for (int i = 0; i < faces.Length; i++)
                triangles.Add(start + faces[i]);
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_Industrial_Approach_Landmarks");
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
