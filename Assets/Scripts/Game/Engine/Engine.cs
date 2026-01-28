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
        Npc npc = GameObject.Find("npc").GetComponent<Npc>();
        npc.setPtw(ptw);
    }

    public void onTick()
    {
        
    }

}
