using UnityEngine;

public class PathTracerWrapper
{   //This class connects World and PathTracer for simple interface
    private World world;
    private PathTracer pt;
    private int[,] simplePath;  //Simple return of what pathTracer creates

    public PathTracerWrapper(World world){
        this.world = world;
	}

    public void refresh(int target)
    {
        refreshPathTracer(target);
        refreshSimplePath();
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
                    pt.setRoad(x, y, -1);
                }
                if(world.isSpecificTile(world.getTile(new Vector3Int(world.getBounds().xMin + x, world.getBounds().yMin + y)), target))
                {
                    pt.setRoad(x, y, 1);
                }
            }
        }
        pt.refresh();
    }

    private void refreshSimplePath()    //Creates simple output of path
    {
        int[,] tracedPath = new int[pt.getBounds().size.x, pt.getBounds().size.y];
        for(int y=0; y < tracedPath.GetLength(1); y++)
        {
            for(int x=0; x < tracedPath.GetLength(0); x++)
            {
                Square sq = pt.getSquare(x, y);
                if(sq != null)
                {
                    tracedPath[x, y] = sq.getDistance();
                }
            }
        }
        simplePath = tracedPath;
    }

    public int getSquareDistance(Vector2Int posToCheck) //Distance to target of algorithm (target: castle)
    {
        Vector2Int pos = posToCheck - (Vector2Int)getBounds().position;
        if(pos.x >= 0 && pos.y>= 0 && pos.x < getBounds().size.x && pos.y < getBounds().size.y)
        {
            return simplePath[pos.x, pos.y];
        }
        return -1;
    }

    public int[,] getSimplePath()
    {
        return simplePath;
    }

    public BoundsInt getBounds()
    {
        return world.getBounds();
    }

}