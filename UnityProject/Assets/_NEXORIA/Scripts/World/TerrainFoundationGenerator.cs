using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Generates a lightweight, irregular terrain foundation for the Aurelis
    /// District 1 graybox. This is a blockout mesh, not final terrain art.
    /// Add this component to a GameObject with a MeshFilter and MeshRenderer.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    [DisallowMultipleComponent]
    public sealed class TerrainFoundationGenerator : MonoBehaviour
    {
        [Header("Footprint")]
        [Min(20f)] [SerializeField] private float radius = 180f;
        [Range(16, 128)] [SerializeField] private int radialSegments = 72;
        [Range(4, 48)] [SerializeField] private int radialRings = 24;
        [Min(0f)] [SerializeField] private float edgeVariation = 22f;

        [Header("Elevation")]
        [SerializeField] private float baseHeight = 0f;
        [Min(0f)] [SerializeField] private float broadHeight = 18f;
        [Min(0f)] [SerializeField] private float detailHeight = 4f;
        [Min(0.0001f)] [SerializeField] private float broadNoiseScale = 0.012f;
        [Min(0.0001f)] [SerializeField] private float detailNoiseScale = 0.055f;

        [Header("Determinism")]
        [SerializeField] private int seed = 404;

        private Mesh generatedMesh;

        private void Awake()
        {
            if (GetComponent<MeshFilter>().sharedMesh == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            if (generatedMesh == null) return;

            if (Application.isPlaying)
                Destroy(generatedMesh);
            else
                DestroyImmediate(generatedMesh);
        }

        [ContextMenu("Rebuild Terrain Foundation")]
        public void Rebuild()
        {
            radialSegments = Mathf.Clamp(radialSegments, 16, 128);
            radialRings = Mathf.Clamp(radialRings, 4, 48);
            radius = Mathf.Max(20f, radius);

            MeshFilter filter = GetComponent<MeshFilter>();
            MeshCollider meshCollider = GetComponent<MeshCollider>();

            if (generatedMesh != null)
            {
                if (Application.isPlaying)
                    Destroy(generatedMesh);
                else
                    DestroyImmediate(generatedMesh);
            }

            generatedMesh = BuildMesh();
            generatedMesh.name = "Aurelis_District1_TerrainFoundation";
            filter.sharedMesh = generatedMesh;

            meshCollider.sharedMesh = null;
            meshCollider.sharedMesh = generatedMesh;
        }

        private Mesh BuildMesh()
        {
            int vertexCount = 1 + radialRings * radialSegments;
            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];
            int[] triangles = new int[radialSegments * (1 + (radialRings - 1) * 2) * 3];

            Vector2 noiseOffset = new Vector2(seed * 0.173f, seed * 0.319f);

            vertices[0] = new Vector3(0f, SampleHeight(0f, 0f, noiseOffset), 0f);
            uvs[0] = new Vector2(0.5f, 0.5f);

            for (int ring = 1; ring <= radialRings; ring++)
            {
                float ringT = ring / (float)radialRings;

                for (int segment = 0; segment < radialSegments; segment++)
                {
                    float angle = segment / (float)radialSegments * Mathf.PI * 2f;
                    float boundaryNoise = Mathf.PerlinNoise(
                        Mathf.Cos(angle) * 1.7f + noiseOffset.x,
                        Mathf.Sin(angle) * 1.7f + noiseOffset.y);

                    float organicRadius = radius + (boundaryNoise - 0.5f) * 2f * edgeVariation;
                    float distance = ringT * organicRadius;
                    float x = Mathf.Cos(angle) * distance;
                    float z = Mathf.Sin(angle) * distance;

                    int index = 1 + (ring - 1) * radialSegments + segment;
                    vertices[index] = new Vector3(x, SampleHeight(x, z, noiseOffset), z);
                    uvs[index] = new Vector2(
                        0.5f + x / (radius * 2f),
                        0.5f + z / (radius * 2f));
                }
            }

            int triangleIndex = 0;

            // Fan from the centre to the first ring.
            for (int segment = 0; segment < radialSegments; segment++)
            {
                int next = (segment + 1) % radialSegments;
                triangles[triangleIndex++] = 0;
                triangles[triangleIndex++] = 1 + next;
                triangles[triangleIndex++] = 1 + segment;
            }

            // Join each remaining pair of rings with quads.
            for (int ring = 1; ring < radialRings; ring++)
            {
                int innerStart = 1 + (ring - 1) * radialSegments;
                int outerStart = 1 + ring * radialSegments;

                for (int segment = 0; segment < radialSegments; segment++)
                {
                    int next = (segment + 1) % radialSegments;
                    int a = innerStart + segment;
                    int b = innerStart + next;
                    int c = outerStart + segment;
                    int d = outerStart + next;

                    triangles[triangleIndex++] = a;
                    triangles[triangleIndex++] = b;
                    triangles[triangleIndex++] = c;
                    triangles[triangleIndex++] = b;
                    triangles[triangleIndex++] = d;
                    triangles[triangleIndex++] = c;
                }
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

        private float SampleHeight(float x, float z, Vector2 offset)
        {
            float broad = Mathf.PerlinNoise(
                x * broadNoiseScale + offset.x,
                z * broadNoiseScale + offset.y);

            float detail = Mathf.PerlinNoise(
                x * detailNoiseScale + offset.y + 31.7f,
                z * detailNoiseScale + offset.x - 12.4f);

            return baseHeight
                + (broad - 0.5f) * 2f * broadHeight
                + (detail - 0.5f) * 2f * detailHeight;
        }
    }
}
