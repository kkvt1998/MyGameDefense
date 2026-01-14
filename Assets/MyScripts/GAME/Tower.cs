using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower: MonoBehaviour
{
    [Header("Tower")]
    public float rangeShoot = 10f;
    public string[] targetTags;
    public Transform headTower;
    [SerializeField]
    private Transform target;
    public int damage = 20;
    private AttackTarget atk;

    [Header ("Audio")]
    public AudioClip shootSfx;
    

    public bool IsDead { get; private set; } = false;
    // public bool IsDead { get; private set; } = false;
    //public Transform GetTransform() => transform;

    void Start()
    {
        atk = GetComponent<AttackTarget>();
    }
    void Update()
    {
        if (IsDead) return;

        HandleRotate();
        FindTargetByTime();
    }
    void FindTargetByTime()
    {
        
        target = FindTarget.FindTheNearestTarget(transform, rangeShoot, targetTags);
        if(target == null)
        {
            Debug.Log("Chua co muc tieu");
            atk.SetTarget(null);
        }
        else
        {
            Debug.Log("Tan cong muc tieu");
            atk.shootSfx = shootSfx;
            atk.SetTarget(target);
            atk.damage = damage;
        }
        
    }
    void HandleRotate()
    {
        if(target != null)
        {
            RotateToTarget.RotateToNearestTarget(headTower, target);
        }
        
    }
}