using UnityEngine;

public class Manager : MonoBehaviour
{
    public GameObject tile;
    public Material tile_mat;
    public int width;
    public int height;

    public int segments;

    private int _pastWidth;
    private int _pastHeight;
    private int _pastSegments;

    private bool pause;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pause = false;
        GenGrid();
    }

    // Update is called once per frame
    void Update()
    {
        if (!pause)
        {
            if (height != _pastHeight)
            {
                pause = true;
                GenGrid();
                pause = false;
            }

            else if (width != _pastWidth)
            {
                pause = true;
                GenGrid();
                pause = false;
            }

            else if (segments != _pastSegments)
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
        Material material_instance;
    

        int i, x;

        for(i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }

        for (i = 0; i < segments; i++)
        {
            for (x = 0; x < segments; x++)
            {
                material_instance = new Material(tile_mat);
                tile.GetComponent<MeshRenderer>().material = material_instance;
                tile.transform.position = new Vector3(i * (width / segments), transform.position.y, x * (height / segments));
                tile_instance = Instantiate(tile, this.transform);
                tile_instance.transform.SetParent(this.transform);
            }
        }
        
        _pastWidth = width;
        _pastHeight = height;
        _pastSegments = segments;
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


}
