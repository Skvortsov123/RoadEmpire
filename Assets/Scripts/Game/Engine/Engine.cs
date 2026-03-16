using UnityEngine;

public class Engine : MonoBehaviour
{
    private World world;
    private PathTracerWrapper ptw;
    private Npc npc;

    public void setup()
    {
        world = gameObject.GetComponentInChildren<World>();
        world.setTile(new Vector3Int(-9, 5), Constants.INDEX_TILE_ROCK);
        ptw = new PathTracerWrapper(world);
        ptw.refresh(Constants.INDEX_TILE_BASE);
        npc = GameObject.Find("npc").GetComponent<Npc>();
        npc.init(ptw);
    }

    public void onTick()
    {
        if (npc != null && npc.stepMove())
        {
            Destroy(npc);
        }
    }

}
