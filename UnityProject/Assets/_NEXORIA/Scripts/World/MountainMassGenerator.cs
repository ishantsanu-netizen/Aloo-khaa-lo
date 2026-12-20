using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.World
{
    /// <summary>
    /// Creates a small group of irregular mountain masses around the Aurelis
    /// graybox footprint. Each mountain is a lightweight radial mesh with
    /// seeded noise and an asymmetric summit.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MountainMassGenerator : MonoBehaviour
    {
        [Header("Mountain Group")]
        [Range(1, 8)] [SerializeField] private int mountainCount = 4;
        [Min(10f)] [SerializeField] private float placementRadius = 155f;
        [SerializeField] private float baseHeight = -2f;
        [SerializeField] private int seed = 404;

        [Header("Mountain Shape")]
        [Min(8f)] [SerializeField] private float baseRadius = 42f;
        [Min(8f)] [SerializeField] private float height = 68f;
        [Range(12, 64)] [SerializeField] private int radialSegments = 32;
        [Range(8, 40)] [SerializeField] private int verticalRings = 20;
        [Min(0f)] [SerializeField] private float irregularity = 9f;
        [Min(0f)] [SerializeField] private float summitOffset = 12f;

        [Header("Collision")]
        [SerializeField] private bool generateColliders = true;

        private Transform generatedRoot;
        private readonly List<Mesh> generatedMeshes = new List<Mesh>();

        [ContextMenu("Rebuild Mountain Masses")]
        public void Rebuild()
        {
            ClearGenerated();
            radialSegments = Mathf.Clamp(radialSegments, 12, 64);
            verticalRings = Mathf.Clamp(verticalRings, 8, 40);

            GameObject rootObject = new GameObject("Generated_Mountain_Masses");
            generatedRoot = rootObject.transform;
            generatedRoot.SetParent(transform, false);

            System.Random random = new System.Random(seed);

            for (int i = 0; i < mountainCount; i++)
            {
                float angle = (Mathf.PI * 2f * i / mountainCount)
                    + RandomRange(random, -0.28f, 0.28f);
                float distance = placementRadius * RandomRange(random, 0.72f, 1.12f);
                Vector3 localPosition = new Vector3(
                    Mathf.Cos(angle) * distance,
                    baseHeight,
                    Mathf.Sin(angle) * distance);

                float radiusScale = RandomRange(random, 0.72f, 1.3f);
                float heightScale = RandomRange(random, 0.68f, 1.28f);
                int mountainSeed = random.Next();

                CreateMountain(i, localPosition, radiusScale, heightScale, mountainSeed);
            }
        }

        private void Awake()
        {
            if (transform.Find("Generated_Mountain_Masses") == null)
                Rebuild();
        }

        private void OnDestroy()
        {
            ClearGenerated();
        }

        private void CreateMountain(
            int index,
            Vector3 localPosition,
            float radiusScale,
            float heightScale,
            int mountainSeed)
        {
            GameObject mountain = new GameObject("Mountain_" + (index + 1).ToString("00"));
            mountain.transform.SetParent(generatedRoot, false);
            mountain.transform.localPosition = localPosition;

            MeshFilter filter = mountain.AddComponent<MeshFilter>();
            MeshRenderer renderer = mountain.AddComponent<MeshRenderer>();

            Mesh mesh = BuildMountainMesh(radiusScale, heightScale, mountainSeed);
            mesh.name = "Aurelis_Mountain_" + (index + 1).ToString("00");
            filter.sharedMesh = mesh;
            generatedMeshes.Add(mesh);

            if (generateColliders)
            {
                MeshCollider collider = mountain.AddComponent<MeshCollider>();
                collider.sharedMesh = mesh;
            }

            // Material is intentionally assigned by the scene artist so the
            // generator does not create hidden per-instance materials.
        }

        private Mesh BuildMountainMesh(float radiusScale, float heightScale, int mountainSeed)
        {
            int vertexCount = 1 + radialSegments * verticalRings;
            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];
            int[] triangles = new int[radialSegments * (1 + (verticalRings - 1) * 2) * 3];

            float radius = baseRadius * radiusScale;
            float mountainHeight = height * heightScale;
            float peakAngle = (mountainSeed % 10000) * 0.0006283f;
            float peakShiftX = Mathf.Cos(peakAngle) * summitOffset;
            float peakShiftZ = Mathf.Sin(peakAngle) * summitOffset;
            Vector2 noiseOffset = new Vector2(mountainSeed * 0.0137f, mountainSeed * 0.0271f);

            vertices[0] = Vector3.zero;
            uvs[0] = new Vector2(0.5f, 0.5f);

            for (int ring = 1; ring <= verticalRings; ring++)
            {
                float t = ring / (float)verticalRings;
                float ringProfile = Mathf.Pow(1f - t, 0.72f);
                float summitBulge = Mathf.Sin(t * Mathf.PI) * 0.12f;

                for (int segment = 0; segment < radialSegments; segment++)
                {
                    float angle = segment / (float)radialSegments * Mathf.PI * 2f;
                    float noise = Mathf.PerlinNoise(
                        Mathf.Cos(angle) * 1.8f + noiseOffset.x + t * 0.7f,
                        Mathf.Sin(angle) * 1.8f + noiseOffset.y + t * 0.7f);

                    float radialNoise = (noise - 0.5f) * 2f * irregularity;
                    float localRadius = Mathf.Max(0f, (radius + radialNoise) * ringProfile);

                    float x = Mathf.Cos(angle) * localRadius * (1f - t)
                        + peakShiftX * t;
                    float z = Mathf.Sin(angle) * localRadius * (1f - t)
                        + peakShiftZ * t;
                    float y = mountainHeight * t
                        + summitBulge * mountainHeight
                        + (noise - 0.5f) * irregularity * 0.35f * (1f - t);

                    int vertexIndex = 1 + (ring - 1) * radialSegments + segment;
                    vertices[vertexIndex] = new Vector3(x, y, z);
                    uvs[vertexIndex] = new Vector2(
                        0.5f + x / (radius * 2f),
                        0.5f + z / (radius * 2f));
                }
            }

            int triangleIndex = 0;

            for (int segment = 0; segment < radialSegments; segment++)
            {
                int next = (segment + 1) % radialSegments;
                triangles[triangleIndex++] = 0;
                triangles[triangleIndex++] = 1 + segment;
                triangles[triangleIndex++] = 1 + next;
            }

            for (int ring = 1; ring < verticalRings; ring++)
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
                    triangles[triangleIndex++] = c;
                    triangles[triangleIndex++] = b;
                    triangles[triangleIndex++] = b;
                    triangles[triangleIndex++] = c;
                    triangles[triangleIndex++] = d;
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

        private static float RandomRange(System.Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }

        private void ClearGenerated()
        {
            Transform existing = transform.Find("Generated_Mountain_Masses");
            if (existing != null)
            {
                if (Application.isPlaying)
                    Destroy(existing.gameObject);
                else
                    DestroyImmediate(existing.gameObject);
            }

            for (int i = 0; i < generatedMeshes.Count; i++)
            {
                Mesh mesh = generatedMeshes[i];
                if (mesh == null) continue;

                if (Application.isPlaying)
                    Destroy(mesh);
                else
                    DestroyImmediate(mesh);
            }

            generatedMeshes.Clear();
            generatedRoot = null;
        }
    }
}
