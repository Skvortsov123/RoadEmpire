using UnityEngine;

public class Game : MonoBehaviour
{
    private Engine engine;
    
    void Awake()
    {
        engine = gameObject.GetComponentInChildren<Engine>();
    }

    void Start()
    {
        engine.setup();
    }

    void Update()
    {
        engine.onTick();

        /*Vector3 m = Input.mousePosition;
        m.z = 0;
        Vector3 w = Camera.main.ScreenToWorldPoint(m);
        int npcX = (int)Mathf.Floor(w.x);
		int npcY = (int)Mathf.Floor(w.y);
        Debug.Log($"Mouse: {npcX}, {npcY}");*/
    }
}
