using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyEnemy : MonoBehaviour
{
    public Transform targetTower;
    public float rangeShoot = 30f;
    public string[] towerTags;

    private Movement move;
    private AttackTarget atk;
    private EnemyHealth enemyHealth;

    public Transform posHit;
    private Animator animator;
    public AudioClip shootSfx;

    public int damage = 10;

    // Start is called before the first frame update
    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();

        enemyHealth.hitPosition = posHit;
        move = GetComponent<Movement>();
        animator = GetComponent<Animator>();
        atk = GetComponent<AttackTarget>();

    }

    // Update is called once per frame
    void Update()
    {
        if (enemyHealth.IsDead)
        {
            atk.ClearTarget();
        }
        else
        {
            FindTower();

        }
    }
    void FindTower()
    {

        targetTower = FindTarget.FindTheNearestTarget(transform, rangeShoot, towerTags);
        if (targetTower == null)
        {
            Debug.Log("Chua tim thay tower");
            move.speed = 2f;

            animator.SetTrigger("idle");
            animator.SetBool("attack", false);
        }
        else
        {
            Debug.Log("da tim thay tower");
            move.speed = 0.1f;
            atk.shootSfx = shootSfx;
            atk.SetTarget(targetTower);
            atk.damage = damage;
            animator.SetBool("attack", true);
        }
    }
}
