using System.CodeDom.Compiler;
using UnityEngine;

// Greates a terrain using Perlin Noise with several noise layers
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class PerlinNoise : MonoBehaviour
{
    public int width = 100;
    public int depth = 100;

    public PerlinParams[] layers;

    private void Start()
    {
        Generate();
    }

    private void OnValidate()
    {
        Generate();
    }

    void Generate()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[(width + 1) * (depth + 1)];
        Vector2[] uvs = new Vector2[(width + 1) * (depth + 1)];
        int[] triangles = new int[width * depth * 6];

        // Generate vertices
        int v = 0;
        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                float y = CalculateHeight(x, z);

                vertices[v] = new Vector3(x, y, z);

                // UV coordinates
                uvs[v] = new Vector2(
                    (float)x / width,
                    (float)z / depth
                );

                v++;
            }
        }

        // Generate triangles
        int t = 0;
        int vert = 0;

        for (int z = 0; z < depth;  z++)
        {
            for (int x = 0; x < width; x++)
            {
                triangles[t++] = vert;
                triangles[t++] = vert + width + 1;
                triangles[t++] = vert + 1;

                triangles[t++] = vert + 1;
                triangles[t++] = vert + width + 1;
                triangles[t++] = vert + width + 2;

                vert++;
            }
            vert++;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;

        // Add a MeshCollider for the terrain
        var meshFilter = GetComponent<MeshFilter>();
        meshFilter.sharedMesh = mesh;

        var collider = GetComponent<MeshCollider>();
        if (collider == null)
            collider = gameObject.AddComponent<MeshCollider>();

        collider.sharedMesh = mesh;
    }

    float CalculateHeight(int x, int z)
    {
        float height = 0f;

        foreach (var layer in layers)
        {
            float xCoord = (x + layer.offsetX) / layer.scale;
            float zCoord = (z + layer.offsetY) / layer.scale;

            float noise = Mathf.PerlinNoise(xCoord, zCoord);
            height += noise * layer.amplitude;
        }
        return height;
    }
}

// Params for layers
[System.Serializable]
public class PerlinParams
{
    public float scale;     // Frequency (zoom level)
    public float amplitude; // Height contribution
    public float offsetX;
    public float offsetY;
}
