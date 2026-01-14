using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton : MonoBehaviour
{
    EnemyHealth enemyHealth;
    public AudioClip hitSfx;
    public Transform posHit;
    // Start is called before the first frame update
    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyHealth.hitsfx = hitSfx;
        enemyHealth.hitPosition = posHit;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
