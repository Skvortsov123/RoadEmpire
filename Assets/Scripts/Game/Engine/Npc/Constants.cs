using UnityEngine;

public static class Constants
{
    //Constants related to npc path tracing
    public const int INDEX_PATH_UNDEFINED = -1; //The alghoritm will define the distance to the target
    public const int INDEX_PATH_TARGET = 1; 

    //Constans related to Tilemap
    public const int INDEX_TILE_GRASS = 0;
    public const int INDEX_TILE_ROCK = 1;
    public const int INDEX_TILE_ROAD = 2;
    public const int INDEX_TILE_BASE = 3;
    public const int INDEX_TILE_GOLDMINE = 4;
    public const int INDEX_TILE_ENEMYBASE = 5;
}