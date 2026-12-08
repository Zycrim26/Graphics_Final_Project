using Unity.Mathematics;
using UnityEngine;

public class PerlinNoise : MonoBehaviour
{
    public int height = 256;
    public int width = 256;

    public float scale = 20f;

    public Vector2 offset = new Vector2(0, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Update()
    {
        Renderer rend = GetComponent<Renderer>();
        rend.material.mainTexture = GenerateTexture();
    }

    // Update is called once per frame
    Texture2D GenerateTexture()
    {
        Texture2D texture = new Texture2D(width, height);
        int x, y;
        Color color;
        for (x = 0; x < width; x++)
        {
            for(y = 0; y < height; y++)
            {
                color = CalcColor(x, y);
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return texture;

    }

    Color CalcColor(int x, int y)
    {
        float xCoord = (float)x / width * scale + offset.x;
        float yCoord = (float)y / height * scale + offset.y;
        float sample = Mathf.PerlinNoise(xCoord, yCoord);
        return new Color(sample, sample, sample);
    }
}
