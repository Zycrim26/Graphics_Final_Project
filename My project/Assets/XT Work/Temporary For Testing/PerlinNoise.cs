using Unity.Mathematics;
using UnityEngine;

public class PerlinNoise : MonoBehaviour
{
    public int height = 256;
    public int width = 256;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
            for(y = 0; x < height; y++)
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
        float xCoord = x / width;
        float yCoord = y / height;
        float sample = Mathf.PerlinNoise(x, y);
        return new Color(sample, sample, sample);
    }
}
