using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public SpawnTimer spawnTimer;

    void Awake()
    {
        instance = this;    
    }
    // Start is called before the first frame update
    void Start()
    {
        spawnTimer.StartTimer();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
