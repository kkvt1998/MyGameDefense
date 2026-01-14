using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpawnTimer : MonoBehaviour
{
    public static SpawnTimer instance;

    public Image spawnImage;
    public float spawnTime;

    private float timer;
    
    public SpawnEnemy spawnEnemy;
    private int wave =0;
    private bool isRunning = false;
    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRunning) return;

        timer += Time.deltaTime;

        spawnImage.fillAmount = timer / spawnTime;
        if (timer >= spawnTime)
        {
            wave++;
            Debug.Log("Wave: " + wave);

            spawnEnemy.StartSpawn(wave);
            spawnEnemy.wave = wave;

            StopTimer();
        }
        
    }
    public void StartTimer()
    {
        timer = 0;
        spawnImage.fillAmount = 0;
        isRunning = true;
        gameObject.SetActive(true);
        

    }
    void StopTimer()
    {
        isRunning = false;
        gameObject.SetActive(false);

    }


}
