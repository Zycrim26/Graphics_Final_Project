using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

//Followed this tutorial for Hexagon Placement https://www.youtube.com/watch?v=EPaSmQ2vtek
//Followed this a bit for perlin noise https://www.youtube.com/watch?v=WB38YL_3ctY

public class Manager : MonoBehaviour
{
    public GameObject tile_prefab;
    public Material tile_material_prefab;
    public int gridSize;

    public Vector2 offset;

    public float variation = 8f;

    public float heightOffset = 2f;

    public float range = 3;

    private int _pastSize;

    private float _pastHeight;

    private Vector2 _pastOffset;

    private float _pastVary; 

    private bool pause;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pause = false;
        GenGrid();
        //ChangeGridType(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (!pause)
        {
            if (gridSize != _pastSize)
            {
                pause = true;
                GenGrid();
                pause = false;
            }

            else if (heightOffset != _pastHeight)
            {
                pause = true;
                GenGrid();
                pause = false;
            }

            else if (variation != _pastVary)
            {
                pause = true;
                GenGrid();
                pause = false;
            }

            else if(offset != _pastOffset)
            {
                pause = true;
                GenGrid();
                pause = false;
            }
        }
    }

    void GenGrid()
    {
        GameObject tile_instance;
        Mesh mesh = Tile.GenHexMesh(1.0f, 1.0f);
        Material material_instance;
    

        int x, y;

        for(x = 0; x < transform.childCount; x++)
        {
            Destroy(transform.GetChild(x).gameObject);
        }


        for (x = 0; x < gridSize; x++)
        {
            for (y = 0; y < gridSize; y++)
            {
                material_instance = new Material(tile_material_prefab);
                tile_prefab.GetComponent<MeshRenderer>().material = material_instance;
                tile_prefab.GetComponent<MeshFilter>().mesh = mesh;
                tile_prefab.transform.position = GetHexPos(new Vector2Int(x, y));
                tile_instance = Instantiate(tile_prefab, this.transform);
                float noise = generateNoise(x, y, variation) * heightOffset;
                tile_instance.transform.localScale = new Vector3(1, noise, 1);
                material_instance.SetInt("_Tile_Type", GetTileType(generateNoise(x, y, variation) * heightOffset));
                tile_instance.transform.SetParent(this.transform);
                //ChangeTile(tile_instance);
                print(generateNoise(x, y, variation));
            }
        }
        

        _pastSize = gridSize;
        _pastHeight = heightOffset;
        _pastOffset = offset;
        _pastVary = variation;
    }

    private float generateNoise(int x, int z, float detailScale)
    {
        float xNoise = (x + this.transform.position.x) / detailScale + offset.x;
        float zNoise = (z + this.transform.position.z) / detailScale + offset.y;
        return Mathf.PerlinNoise(xNoise, zNoise);
    }

    private int GetTileType(float noise)
    {
        int type;
        if(noise > range + 0.5) { type = 1;  }
        else if(noise < range - 0.5) { type = 3;  }
        else { type = 2; }
        return type;
    }

    public Vector3 GetHexPos(Vector2Int coord)
    {
        int column = coord.x;
        int row = coord.y;

        bool shouldOffset = (column % 2) == 0;

        float width, height;
        float size = 1.0f;
        width = 2f * size;
        height = Mathf.Sqrt(3f * size);

        float horizontalDistance = width * (3f / 4f);
        float verticalDistance = height;

        float offset;
        if (shouldOffset) { offset = height / 2; }
        else offset = 0;

        return new Vector3(column * horizontalDistance, 0, (row * verticalDistance) - offset);
    }

    

    void TextureGrid()
    {

    }



    void ChangeTile(int index)
    {
        MeshRenderer rend = transform.GetChild(index).GetComponent<MeshRenderer>();
        int type = rend.material.GetInt("_Tile_Type");
        rend.material.SetInt("_Tile_Type", (type + 1) % 3);
    }

    void ChangeTile(GameObject tile, int type)
    {
        MeshRenderer rend = tile.gameObject.GetComponent<MeshRenderer>();
        rend.material.SetInt("_Tile_Type",  type);
    }

    void ChangeGridType(int type)
    {
        int i;
        MeshRenderer rend;
        for (i = 0; i < transform.childCount; i++)
        {
            rend = transform.GetChild(i).GetComponent<MeshRenderer>();
            rend.material.SetInt("_Tile_Type", type);
        }
    }


}
