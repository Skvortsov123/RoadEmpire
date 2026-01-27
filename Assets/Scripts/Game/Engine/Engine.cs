using UnityEngine;

public class Engine : MonoBehaviour
{
    private World world;
    private PathTracerWrapper ptw;

    public void setup()
    {
        world = gameObject.GetComponentInChildren<World>();
        world.setTile(new Vector3Int(-9, 5), 1);
        ptw = new PathTracerWrapper(world);
        ptw.refresh(3);
        printTracedPath(ptw.getSimplePath());
        Npc npc = GameObject.Find("npc").GetComponent<Npc>();
        npc.setPtw(ptw);
    }

    public void onTick()
    {
        
    }

    private void printTracedPath(int[,] traced)
    {
        for (int y = traced.GetLength(1)-1; y >= 0 ; y--)
        {
            string row = "";
            for (int x = 0; x < traced.GetLength(0); x++)
            {
                row += traced[x, y].ToString().PadLeft(3);
            }
            Debug.Log(row);
        }
    }
}
