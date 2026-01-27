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
    }
}
