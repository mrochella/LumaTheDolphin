using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterWave : MonoBehaviour
{
    [Header("Water Dimensions")]
    [SerializeField] private float width = 10f;
    [SerializeField] private float height = 5f;
    [SerializeField] private int segments = 50; 

    private MeshFilter meshFilter;
    private Mesh waterMesh;

    void OnEnable()
    {
        GenerateWaterMesh();
    }

    void OnValidate()
    {
        GenerateWaterMesh();
    }

    void GenerateWaterMesh()
    {
        meshFilter = GetComponent<MeshFilter>();
        
        // Cek jika mesh sudah ada, gunakan lagi
        waterMesh = meshFilter.sharedMesh;
        if (waterMesh == null)
        {
            waterMesh = new Mesh();
            waterMesh.name = "Water Wave";
            meshFilter.mesh = waterMesh;
        }

        // Create vertices
        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        Vector2[] uvs = new Vector2[vertices.Length];

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float x = -width / 2f + width * t;

            // Top vertex (surface)
            vertices[i * 2] = new Vector3(x, 0, 0);
            uvs[i * 2] = new Vector2(t, 1); // UV.y = 1

            // Bottom vertex
            vertices[i * 2 + 1] = new Vector3(x, -height, 0);
            uvs[i * 2 + 1] = new Vector2(t, 0); // UV.y = 0
        }

        // Create triangles
        int[] triangles = new int[segments * 6];
        for (int i = 0; i < segments; i++)
        {
            int baseIndex = i * 2;
            int triIndex = i * 6;

            triangles[triIndex] = baseIndex;
            triangles[triIndex + 1] = baseIndex + 2;
            triangles[triIndex + 2] = baseIndex + 1;

            triangles[triIndex + 3] = baseIndex + 1;
            triangles[triIndex + 4] = baseIndex + 2;
            triangles[triIndex + 5] = baseIndex + 3;
        }

        waterMesh.Clear(); // Hapus data lama sebelum assign baru
        waterMesh.vertices = vertices;
        waterMesh.uv = uvs;
        waterMesh.triangles = triangles;
        waterMesh.RecalculateNormals();
        waterMesh.RecalculateBounds();
    }
}
