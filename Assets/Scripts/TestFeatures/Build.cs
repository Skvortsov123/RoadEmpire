using UnityEngine;
using UnityEngine.Tilemaps;

public class Build : MonoBehaviour
{
    public Tilemap tilemap;
    public Tile tileGrass;
    public Tile tileRoad;

    void Start()
    {
        
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0; // if 2D
        int intX = Mathf.FloorToInt(mousePos.x);
        int intY = Mathf.FloorToInt(mousePos.y);

        // Left mouse click
        if (Input.GetMouseButtonDown(0) && tilemap.GetTile(new Vector3Int(intX, intY, 0)) == tileGrass)
        {
            tilemap.SetTile(new Vector3Int(intX, intY, 0), tileRoad);
        }
    }
}
