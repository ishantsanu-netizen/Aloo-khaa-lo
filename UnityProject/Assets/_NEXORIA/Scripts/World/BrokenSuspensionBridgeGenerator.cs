using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Builds a stylized broken suspension bridge for the Aurelis opening crossing.
    /// Geometry is generated once as a combined static mesh; this is a graybox prop,
    /// not a physically simulated bridge.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BrokenSuspensionBridgeGenerator : MonoBehaviour
    {
        [Header("Bridge Route (Local Space)")]
        [SerializeField] private Vector3 startPoint = new Vector3(-32f, 0f, 0f);
        [SerializeField] private Vector3 endPoint = new Vector3(32f, -2f, 0f);

        [Header("Deck")]
        [Min(1f)] [SerializeField] private float deckWidth = 5f;
        [Min(0.2f)] [SerializeField] private float deckThickness = 0.45f;
        [Min(1f)] [SerializeField] private float plankLength = 2.2f;
        [Range(8, 64)] [SerializeField] private int plankCount = 30;
        [Range(0f, 0.7f)] [SerializeField] private float damageRatio = 0.28f;
        [Range(0.05f, 0.45f)] [SerializeField] private float forcedGapPosition = 0.58f;
        [Range(0.02f, 0.25f)] [SerializeField] private float forcedGapSize = 0.12f;

        [Header("Suspension Structure")]
        [Min(2f)] [SerializeField] private float towerHeight = 10f;
        [Min(0.08f)] [SerializeField] private float cableRadius = 0.16f;
        [Min(0.03f)] [SerializeField] private float hangerRadius = 0.055f;
        [Range(4, 12)] [SerializeField] private int cableSides = 6;
        [Range(8, 48)] [SerializeField] private int cableSegments = 24;
        [SerializeField] private bool includeBrokenHangers = true;

        [Header("Determinism")]
        [SerializeField] private int seed = 404;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (transform.Find("Generated_Broken_Suspension_Bridge") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            DestroyGeneratedMesh();
        }

        [ContextMenu("Rebuild Broken Suspension Bridge")]
        public void Rebuild()
        {
            ClearGenerated();

            Vector3 direction = endPoint - startPoint;
            direction.y = 0f;
            if (direction.sqrMagnitude < 1f)
            {
                Debug.LogWarning("Bridge start and end points must be separated.", this);
                return;
            }

            Vector3 forward = direction.normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            Vector3 deckStart = startPoint;
            Vector3 deckEnd = endPoint;

            MeshAccumulator builder = new MeshAccumulator();
            System.Random random = new System.Random(seed);

            AddDeckPlanks(builder, forward, right, random);
            AddTowerFrames(builder, forward, right);
            AddSuspensionCables(builder, forward, right);
            AddHangers(builder, forward, right, random);

            generatedMesh = builder.ToMesh("Aurelis_Broken_Suspension_Bridge");
            GameObject bridge = new GameObject("Generated_Broken_Suspension_Bridge");
            bridge.transform.SetParent(transform, false);
            MeshFilter filter = bridge.AddComponent<MeshFilter>();
            MeshRenderer renderer = bridge.AddComponent<MeshRenderer>();
            filter.sharedMesh = generatedMesh;

            // Assign a shared bridge graybox material to this renderer in the scene.
        }

        private void AddDeckPlanks(MeshAccumulator builder, Vector3 forward, Vector3 right, System.Random random)
        {
            for (int i = 0; i < plankCount; i++)
            {
                float t = (i + 0.5f) / plankCount;
                if (IsInsideForcedGap(t)) continue;
                if (random.NextDouble() < damageRatio) continue;

                Vector3 center = Vector3.Lerp(startPoint, endPoint, t);
                float sway = Mathf.Sin(t * Mathf.PI * 2f) * 0.25f;
                center += right * sway;

                float segmentLength = Vector3.Distance(startPoint, endPoint) / plankCount;
                float length = Mathf.Min(plankLength, segmentLength * 0.94f);
                float tilt = Mathf.Sin(t * 7f + seed) * 1.2f;
                Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up) *
                                     Quaternion.Euler(0f, 0f, tilt);

                builder.AddBox(center, new Vector3(deckWidth, deckThickness, length), rotation);
            }
        }

        private void AddTowerFrames(MeshAccumulator builder, Vector3 forward, Vector3 right)
        {
            float[] towerPositions = { 0.18f, 0.82f };
            foreach (float t in towerPositions)
            {
                Vector3 basePoint = Vector3.Lerp(startPoint, endPoint, t);
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 foot = basePoint + right * side * (deckWidth * 0.72f);
                    Vector3 top = foot + Vector3.up * towerHeight;
                    builder.AddBeam(foot, top, 0.42f);
                }

                Vector3 crossCenter = basePoint + Vector3.up * towerHeight;
                builder.AddBox(crossCenter, new Vector3(deckWidth * 1.65f, 0.42f, 0.5f),
                    Quaternion.LookRotation(forward, Vector3.up));
            }
        }

        private void AddSuspensionCables(MeshAccumulator builder, Vector3 forward, Vector3 right)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = startPoint + right * side * (deckWidth * 0.72f) + Vector3.up * (towerHeight * 0.82f);
                Vector3 b = endPoint + right * side * (deckWidth * 0.72f) + Vector3.up * (towerHeight * 0.82f);

                List<Vector3> cablePath = new List<Vector3>();
                for (int i = 0; i <= cableSegments; i++)
                {
                    float t = i / (float)cableSegments;
                    Vector3 point = Vector3.Lerp(a, b, t);
                    point.y += towerHeight * 0.18f * (4f * t * (1f - t));
                    cablePath.Add(point);
                }
                builder.AddTube(cablePath, cableRadius, cableSides);
            }
        }

        private void AddHangers(MeshAccumulator builder, Vector3 forward, Vector3 right, System.Random random)
        {
            const int hangerCount = 18;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 1; i < hangerCount; i++)
                {
                    float t = i / (float)hangerCount;
                    if (IsInsideForcedGap(t)) continue;
                    if (includeBrokenHangers && random.NextDouble() < 0.22) continue;

                    Vector3 deck = Vector3.Lerp(startPoint, endPoint, t);
                    deck += right * side * (deckWidth * 0.72f);
                    deck.y += 0.15f;

                    Vector3 cable = Vector3.Lerp(startPoint, endPoint, t);
                    cable += right * side * (deckWidth * 0.72f);
                    cable.y += towerHeight * 0.82f + towerHeight * 0.18f * (4f * t * (1f - t));

                    builder.AddBeam(deck, cable, hangerRadius);
                }
            }
        }

        private bool IsInsideForcedGap(float t)
        {
            return Mathf.Abs(t - forcedGapPosition) < forcedGapSize * 0.5f;
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_Broken_Suspension_Bridge");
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
                int start = vertices.Count;
                Vector3 h = size * 0.5f;
                Vector3[] corners =
                {
                    new Vector3(-h.x,-h.y,-h.z), new Vector3(h.x,-h.y,-h.z),
                    new Vector3(h.x,h.y,-h.z), new Vector3(-h.x,h.y,-h.z),
                    new Vector3(-h.x,-h.y,h.z), new Vector3(h.x,-h.y,h.z),
                    new Vector3(h.x,h.y,h.z), new Vector3(-h.x,h.y,h.z)
                };

                foreach (Vector3 corner in corners)
                {
                    vertices.Add(center + rotation * corner);
                    uvs.Add(Vector2.zero);
                }

                int[] faces =
                {
                    0,2,1, 0,3,2, 4,5,6, 4,6,7,
                    0,1,5, 0,5,4, 1,2,6, 1,6,5,
                    2,3,7, 2,7,6, 3,0,4, 3,4,7
                };
                foreach (int index in faces) triangles.Add(start + index);
            }

            public void AddBeam(Vector3 from, Vector3 to, float width)
            {
                Vector3 delta = to - from;
                if (delta.sqrMagnitude < 0.0001f) return;
                AddBox((from + to) * 0.5f,
                    new Vector3(width, delta.magnitude, width),
                    Quaternion.FromToRotation(Vector3.up, delta.normalized));
            }

            public void AddTube(IList<Vector3> path, float radius, int sides)
            {
                if (path == null || path.Count < 2) return;
                int start = vertices.Count;

                for (int i = 0; i < path.Count; i++)
                {
                    Vector3 tangent = i == 0
                        ? (path[1] - path[0]).normalized
                        : i == path.Count - 1
                            ? (path[i] - path[i - 1]).normalized
                            : (path[i + 1] - path[i - 1]).normalized;

                    Vector3 axisA = Vector3.Cross(tangent, Vector3.up);
                    if (axisA.sqrMagnitude < 0.001f) axisA = Vector3.right;
                    axisA.Normalize();
                    Vector3 axisB = Vector3.Cross(tangent, axisA).normalized;

                    for (int s = 0; s < sides; s++)
                    {
                        float angle = s * Mathf.PI * 2f / sides;
                        Vector3 offset = (axisA * Mathf.Cos(angle) + axisB * Mathf.Sin(angle)) * radius;
                        vertices.Add(path[i] + offset);
                        uvs.Add(new Vector2(s / (float)sides, i / (float)(path.Count - 1)));
                    }
                }

                for (int i = 0; i < path.Count - 1; i++)
                {
                    for (int s = 0; s < sides; s++)
                    {
                        int next = (s + 1) % sides;
                        int a = start + i * sides + s;
                        int b = start + i * sides + next;
                        int c = start + (i + 1) * sides + s;
                        int d = start + (i + 1) * sides + next;
                        triangles.Add(a); triangles.Add(c); triangles.Add(b);
                        triangles.Add(b); triangles.Add(c); triangles.Add(d);
                    }
                }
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
