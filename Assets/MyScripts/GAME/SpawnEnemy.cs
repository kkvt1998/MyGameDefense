using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    
    [Header("Skeleton")]
    public GameObject skeletonPrefab;
    public Transform posSkeleton;
    public Transform[] Waypoint1;

    [Header("Burrow")]
    public GameObject burrowPrefab;
    public Transform posBurrow;
    public Transform[] Waypoint2;
    [Header("FlyEnemy")]
    public GameObject flyEnemyPrefab;
    public Transform posFlyEnemy;
    public Transform[] Waypoint3;

    public int wave;

    private int maxEnemy;
    private int liveEnemy;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    
    public void StartSpawn(int wave)
    {
        maxEnemy = Random.Range(5, 7);
        liveEnemy = maxEnemy;
        StartCoroutine(SpawnEnemyDelay(wave));
    }

    IEnumerator SpawnEnemyDelay(int wave)
    {

        for (int i = 0; i < maxEnemy; i++) {
            yield return new WaitForSeconds(2f);
            switch (wave)
            {
                case 1:
                    SpawnTheSkeleton();
                    break;
                case 2:
                    SpawnTheBurrow();
                    break;
                case 3:
                    SpawnTheFlyEnemy();
                    break;
            }
        }
        
    }
    void SpawnTheSkeleton()
    {
        GameObject skeleton = Instantiate(skeletonPrefab, posSkeleton.position, Quaternion.identity);
        skeleton.GetComponent<EnemyHealth>().SetSpawner(this);
        Movement skeletonObj = skeleton.GetComponent<Movement>();
        if (skeletonObj != null) 
        {
            skeletonObj.Waypoints = Waypoint1;
        }
    }
    void SpawnTheBurrow()
    {
        GameObject burrow = Instantiate(burrowPrefab, posBurrow.position, Quaternion.identity);
        burrow.GetComponent<EnemyHealth>().SetSpawner(this);
        Movement burrowObj = burrow.GetComponent<Movement>();
        if (burrowObj != null) 
        {
            burrowObj.Waypoints = Waypoint2;
        }
    }
    void SpawnTheFlyEnemy()
    {
        GameObject flyEnemy = Instantiate(flyEnemyPrefab, posFlyEnemy.position, Quaternion.identity);
        
        Movement flyEnemyObj = flyEnemy.GetComponent<Movement>();
        if(flyEnemyObj != null) 
        {
            flyEnemyObj.Waypoints = Waypoint3;
        }
    }
    //----------------------------LOGIC SPAWN---------------------------
    public void EnemyDead()
    {
        liveEnemy--;
        if(liveEnemy <= 0)
        {
            SpawnTimer.instance.StartTimer();
        }
    }
    
}
