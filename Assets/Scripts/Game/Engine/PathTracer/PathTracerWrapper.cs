using UnityEngine;

public class PathTracerWrapper
{   //This class connects World and PathTracer for simple interface 

    private World world;
    private PathTracer pt;

    public PathTracerWrapper(World world){
        this.world = world;
	}

    public void refresh(int target)
    {
        refreshPathTracer(target);
    }

    private void refreshPathTracer(int target)  //Build & run simulation. Target = where npc want to come
    {
        pt = new PathTracer(world.getBounds());
        for(int y=0; y < pt.getBounds().size.y; y++)
        {
            for(int x=0; x < pt.getBounds().size.x; x++)
            {
                if (world.isRoad(new Vector3Int(world.getBounds().xMin + x, world.getBounds().yMin + y)))
                {
                    pt.setRoad(x, y, Constants.INDEX_PATH_UNDEFINED);
                }
                if(world.isSpecificTile(world.getTile(new Vector3Int(world.getBounds().xMin + x, world.getBounds().yMin + y)), target))
                {
                    pt.setRoad(x, y, Constants.INDEX_PATH_TARGET);
                }
            }
        }
        pt.refresh();
    }

    public int getSquareDistance(Vector2Int posToCheck) //Distance to target of algorithm (target: castle)
    {
        Vector2Int pos = posToCheck - (Vector2Int)getBounds().position;
        Square sq = pt.getSquare(pos.x, pos.y);
        if(pos.x >= 0 && pos.y>= 0 && pos.x < getBounds().size.x && pos.y < getBounds().size.y)
        {
            if(pt != null && sq != null)
            {
                return sq.getDistance();
            }
        }
        return -1;
    }

    public BoundsInt getBounds()
    {
        return world.getBounds();
    }

}