using UnityEngine;

/// Procedural mesh: builds a (p,q) torus knot completely in code.
/// A centre curve winds p times around the Y axis and q times through the hole.
/// Around every point of the curve a ring of vertices is placed (a tube), using a
/// local frame: T = tangent, B = binormal, N = normal. Neighbouring rings are joined
/// with two triangles per quad. Normals point out of the tube, UVs run along it.
/// Every frame the tube radius ripples along the curve, so the vertices are
/// recalculated and written back to the mesh (dynamic mesh).
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralKnot : MonoBehaviour
{
    [Header("Shape")]
    public int p = 2;                 // turns around the axis
    public int q = 3;                 // turns through the hole
    public float scale = 0.35f;       // overall size
    public float tubeRadius = 0.12f;
    [Range(16, 400)] public int segments = 200;      // rings along the curve
    [Range(3, 32)] public int tubeSegments = 16;     // vertices per ring

    [Header("Animation")]
    public float rippleAmount = 0.35f;   // 0 = no ripple
    public float rippleSpeed = 2f;
    public float spinSpeed = 20f;        // degrees per second around Y

    Mesh mesh;
    Vector3[] vertices;
    Vector3[] normals;
    MeshCollider meshCollider;

    void OnEnable()
    {
        Build();
    }

    void OnValidate()
    {
        if (isActiveAndEnabled) Build();
    }

    void Build()
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "Procedural Torus Knot" };
            mesh.hideFlags = HideFlags.DontSave;   // generated, not saved in the scene
        }
        mesh.Clear();

        int ringVerts = tubeSegments + 1;          // +1: duplicate seam vertex for clean UVs
        int count = (segments + 1) * ringVerts;
        vertices = new Vector3[count];
        normals = new Vector3[count];
        Vector2[] uvs = new Vector2[count];
        int[] triangles = new int[segments * tubeSegments * 6];

        // triangles: two per quad between ring i and ring i+1
        int t = 0;
        for (int i = 0; i < segments; i++)
        {
            for (int j = 0; j < tubeSegments; j++)
            {
                int a = i * ringVerts + j;
                int b = a + ringVerts;
                // clockwise when seen from outside = front face in Unity
                triangles[t++] = a; triangles[t++] = a + 1; triangles[t++] = b;
                triangles[t++] = a + 1; triangles[t++] = b + 1; triangles[t++] = b;
            }
        }

        // UVs: u along the knot, v around the tube
        for (int i = 0; i <= segments; i++)
            for (int j = 0; j <= tubeSegments; j++)
                uvs[i * ringVerts + j] = new Vector2((float)i / segments * 4f, (float)j / tubeSegments);

        UpdateVertices(0f);
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;

        if (Application.isPlaying)
        {
            meshCollider = GetComponent<MeshCollider>();
            if (meshCollider != null) meshCollider.sharedMesh = mesh;  // clickable exhibit
        }
    }

    Vector3 Curve(float u)
    {
        // torus knot centre line
        float r = 2f + Mathf.Cos(q * u);
        return new Vector3(r * Mathf.Cos(p * u), -Mathf.Sin(q * u), r * Mathf.Sin(p * u)) * scale;
    }

    void UpdateVertices(float time)
    {
        int ringVerts = tubeSegments + 1;
        for (int i = 0; i <= segments; i++)
        {
            float u = (float)i / segments * Mathf.PI * 2f;
            Vector3 c = Curve(u);
            Vector3 T = (Curve(u + 0.01f) - c).normalized;      // tangent (direction of the curve)
            Vector3 B = Vector3.Cross(T, c).normalized;         // binormal
            Vector3 N = Vector3.Cross(B, T);                    // normal (perpendicular to both)

            float radius = tubeRadius * (1f + rippleAmount * Mathf.Sin(u * 12f - time * rippleSpeed));

            for (int j = 0; j <= tubeSegments; j++)
            {
                float a = (float)j / tubeSegments * Mathf.PI * 2f;
                Vector3 dir = Mathf.Cos(a) * N + Mathf.Sin(a) * B;   // points out of the tube
                vertices[i * ringVerts + j] = c + dir * radius;
                normals[i * ringVerts + j] = dir;
            }
        }
    }

    void Update()
    {
        if (!Application.isPlaying || mesh == null) return;

        if (rippleAmount != 0f)
        {
            UpdateVertices(Time.time);
            mesh.vertices = vertices;   // send the moved vertices to the GPU
            mesh.normals = normals;
            mesh.RecalculateBounds();
        }
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }
}
