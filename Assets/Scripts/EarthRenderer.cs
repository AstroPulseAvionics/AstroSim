using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class EarthRenderer : MonoBehaviour
{
    public int segments = 200;
    public float radius = 100f;
    public Color fillColor = Color.blue;

    private Mesh mesh;
    private MeshRenderer meshRenderer;

    void Awake()
    {
        GenerateMesh();
    }

    // Called whenever you change values in the Inspector
    void OnValidate()
    {
        GenerateMesh();
    }

    void GenerateMesh()
    {
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "CircleMesh";
            GetComponent<MeshFilter>().mesh = mesh;
        }

        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();

            // Use sharedMaterial in edit mode to avoid leaking
            if (meshRenderer.sharedMaterial == null)
                meshRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        // vertices
        Vector3[] vertices = new Vector3[segments + 1];
        vertices[0] = Vector3.zero;

        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
        }

        // triangles
        int[] triangles = new int[segments * 3];
        for (int i = 0; i < segments; i++)
        {
            int start = i * 3;
            triangles[start] = 0;
            triangles[start + 1] = i + 1;
            triangles[start + 2] = (i + 2 > segments) ? 1 : i + 2;
        }

        // assign
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;

        // color
        meshRenderer.sharedMaterial.color = fillColor;
    }
}
