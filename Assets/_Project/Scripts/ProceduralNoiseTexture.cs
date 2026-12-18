using UnityEngine;

/// Generates a seamless (tileable) Perlin-noise texture FROM CODE when the game starts
/// and puts it on this object's material. This is our procedural texture.
[RequireComponent(typeof(Renderer))]
public class ProceduralNoiseTexture : MonoBehaviour
{
    [SerializeField] private int size = 256;                 // texture is size x size pixels
    [SerializeField] private float scale = 6f;               // how many noise "blobs" fit across the texture
    [SerializeField] private int octaves = 4;                // layers of finer and finer detail
    [SerializeField] private string textureProperty = "_BaseMap";

    private void Start()
    {
        Texture2D texture = GenerateTexture();
        // .material makes a copy for this object, so other objects are not changed
        GetComponent<Renderer>().material.SetTexture(textureProperty, texture);
    }

    private Texture2D GenerateTexture()
    {
        // true = create mipmaps (smaller versions used when the surface is far away)
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
        texture.wrapMode = TextureWrapMode.Repeat;     // needed so the scrolling UVs can repeat the texture
        texture.filterMode = FilterMode.Bilinear;

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size;
                float v = (float)y / size;
                float value = FractalNoise(u, v);
                pixels[y * size + x] = new Color(value, value, value, 1f);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(true);   // upload to the GPU and build the mipmaps
        return texture;
    }

    /// Fractal noise: several octaves of Perlin noise added together,
    /// each with double the frequency and half the strength of the one before.
    private float FractalNoise(float u, float v)
    {
        float total = 0f, amplitude = 1f, maxValue = 0f, frequency = 1f;
        for (int i = 0; i < octaves; i++)
        {
            total += TileablePerlin(u, v, scale * frequency) * amplitude;
            maxValue += amplitude;
            amplitude *= 0.5f;
            frequency *= 2f;
        }
        return total / maxValue;   // back to the 0..1 range
    }

    /// Perlin noise that repeats seamlessly: we blend 4 samples taken one "period" apart,
    /// so the left edge matches the right edge and the top matches the bottom.
    private static float TileablePerlin(float u, float v, float period)
    {
        float x = u * period + 100f;   // +100 keeps the coordinates positive
        float y = v * period + 100f;
        float a = Mathf.PerlinNoise(x, y);
        float b = Mathf.PerlinNoise(x - period, y);
        float c = Mathf.PerlinNoise(x, y - period);
        float d = Mathf.PerlinNoise(x - period, y - period);
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }
}
