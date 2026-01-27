using System.Drawing;
using UnityEngine;
using UnityEngine.Tilemaps;

public class World : MonoBehaviour
{   //Contains world tiles
    private Tilemap tilemap;
    public TileBase[] tiles;    //0:grass, 1:rock, 2:road, 3:base, 4:goldMine, 5:enemyBase

    void Awake()
    {
        tilemap = gameObject.GetComponentInChildren<Tilemap>();
    }

    public bool setTile(Vector3Int pos, int type)
    {
        if(type < tiles.Length)
        {
            tilemap.SetTile(pos, tiles[type]);
            return true;
        }
        return false;
    }

    public TileBase getTile(Vector3Int pos)
    {
        return tilemap.GetTile(pos);
    }

    public BoundsInt getBounds()
    {
        return tilemap.cellBounds;
    }

    //is...

    public bool isSpecificTile(TileBase tile, int type)
    {
        return tile != null && tile == tiles[type];
    }

    public bool isRoad(TileBase tile)
    {
        return isSpecificTile(tile, 2);
    }

    public bool isRoad(Vector3Int pos)
    {
        return isRoad(getTile(pos));
    }

    public bool isCastle(TileBase tile)
    {
        return isSpecificTile(tile, 3);
    }
    
    public bool isCastle(Vector3Int pos)
    {
        return isCastle(getTile(pos));
    }

    //TODO: loadMap() from disk
}
