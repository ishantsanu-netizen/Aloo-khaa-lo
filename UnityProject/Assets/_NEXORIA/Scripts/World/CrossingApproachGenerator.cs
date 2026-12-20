using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Generates the two safe landing platforms and short approach decks
    /// that connect the Aurelis riverbanks to the broken suspension bridge.
    /// Match startPoint and endPoint to BrokenSuspensionBridgeGenerator.
    /// This is static graybox geometry, not a traversal or physics system.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CrossingApproachGenerator : MonoBehaviour
    {
        [Header("Bridge Endpoints (match Piece 5, local space)")]
        [SerializeField] private Vector3 startPoint = new Vector3(-32f, 0f, 0f);
        [SerializeField] private Vector3 endPoint = new Vector3(32f, -2f, 0f);

        [Header("Landing Platforms")]
        [Min(6f)] [SerializeField] private float landingWidth = 11f;
        [Min(4f)] [SerializeField] private float landingLength = 12f;
        [Min(0.2f)] [SerializeField] private float landingThickness = 0.8f;

        [Header("Bank Approaches")]
        [Min(4f)] [SerializeField] private float approachLength = 16f;
        [Min(3f)] [SerializeField] private float approachWidth = 7f;
        [Min(0.2f)] [SerializeField] private float approachThickness = 0.65f;
        [Min(0f)] [SerializeField] private float approachSlopeOffset = 0.25f;

        [Header("Edge Markers")]
        [SerializeField] private bool addLandingMarkers = true;
        [Min(0.2f)] [SerializeField] private float markerSize = 0.55f;
        [Min(0.5f)] [SerializeField] private float markerHeight = 1.1f;
        [Min(0f)] [SerializeField] private float markerInset = 1.1f;

        [Header("Collision")]
        [SerializeField] private bool generateCombinedCollider = false;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Crossing_Approaches") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyGeneratedMesh();
        }

        [ContextMenu("Rebuild Crossing Approaches")]
        public void Rebuild()
        {
            ClearGenerated();

            Vector3 span = endPoint - startPoint;
            span.y = 0f;
            if (span.sqrMagnitude < 1f)
            {
                Debug.LogWarning("Crossing endpoints must be separated.", this);
                return;
            }

            Vector3 forward = span.normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            MeshAccumulator builder = new MeshAccumulator();

            AddLandingAndApproach(builder, startPoint, -forward, forward, right, 0f);
            AddLandingAndApproach(builder, endPoint, forward, forward, right, approachSlopeOffset);

            generatedMesh = builder.ToMesh("Aurelis_Crossing_Approaches");

            GameObject generated = new GameObject("Generated_Crossing_Approaches");
            generated.transform.SetParent(transform, false);

            MeshFilter filter = generated.AddComponent<MeshFilter>();
            MeshRenderer renderer = generated.AddComponent<MeshRenderer>();
            filter.sharedMesh = generatedMesh;

            if (generateCombinedCollider)
            {
                MeshCollider collider = generated.AddComponent<MeshCollider>();
                collider.sharedMesh = generatedMesh;
            }
        }

        private void AddLandingAndApproach(
            MeshAccumulator builder,
            Vector3 bridgeEnd,
            Vector3 outward,
            Vector3 bridgeForward,
            Vector3 right,
            float slopeOffset)
        {
            Quaternion rotation = Quaternion.LookRotation(bridgeForward, Vector3.up);
            Vector3 landingCenter = bridgeEnd - Vector3.up * (landingThickness * 0.5f);
            builder.AddBox(
                landingCenter,
                new Vector3(landingWidth, landingThickness, landingLength),
                rotation);

            // The approach begins at the outside edge of the landing and extends onto the bank.
            Vector3 approachCenter = bridgeEnd
                + outward * (landingLength * 0.5f + approachLength * 0.5f)
                + Vector3.down * (approachThickness * 0.5f + slopeOffset * 0.5f);

            Quaternion approachRotation = Quaternion.LookRotation(outward, Vector3.up);
            builder.AddBox(
                approachCenter,
                new Vector3(approachWidth, approachThickness, approachLength),
                approachRotation);

            if (!addLandingMarkers) return;

            float halfWidth = landingWidth * 0.5f - markerInset;
            float halfLength = landingLength * 0.5f - markerInset;
            Vector3 markerBase = bridgeEnd + Vector3.up * (markerHeight * 0.5f);

            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    Vector3 markerPosition = markerBase
                        + right * (side * halfWidth)
                        + outward * (end * halfLength);

                    builder.AddBox(
                        markerPosition,
                        new Vector3(markerSize, markerHeight, markerSize),
                        Quaternion.identity);
                }
            }
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_Crossing_Approaches");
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

        private sealed class MeshAccumulator
        {
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<int> triangles = new List<int>();
            private readonly List<Vector2> uvs = new List<Vector2>();

            public void AddBox(Vector3 center, Vector3 size, Quaternion rotation)
            {
                int first = vertices.Count;
                Vector3 half = size * 0.5f;
                Vector3[] corners =
                {
                    new Vector3(-half.x, -half.y, -half.z),
                    new Vector3( half.x, -half.y, -half.z),
                    new Vector3( half.x,  half.y, -half.z),
                    new Vector3(-half.x,  half.y, -half.z),
                    new Vector3(-half.x, -half.y,  half.z),
                    new Vector3( half.x, -half.y,  half.z),
                    new Vector3( half.x,  half.y,  half.z),
                    new Vector3(-half.x,  half.y,  half.z)
                };

                foreach (Vector3 corner in corners)
                {
                    vertices.Add(center + rotation * corner);
                    uvs.Add(Vector2.zero);
                }

                int[] boxTriangles =
                {
                    0, 2, 1, 0, 3, 2,
                    4, 5, 6, 4, 6, 7,
                    0, 1, 5, 0, 5, 4,
                    1, 2, 6, 1, 6, 5,
                    2, 3, 7, 2, 7, 6,
                    3, 0, 4, 3, 4, 7
                };

                foreach (int index in boxTriangles)
                    triangles.Add(first + index);
            }

            public Mesh ToMesh(string meshName)
            {
                Mesh mesh = new Mesh();
                mesh.name = meshName;
                mesh.indexFormat = vertices.Count > 65535
                    ? UnityEngine.Rendering.IndexFormat.UInt32
                    : UnityEngine.Rendering.IndexFormat.UInt16;
                mesh.SetVertices(vertices);
                mesh.SetUVs(0, uvs);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
