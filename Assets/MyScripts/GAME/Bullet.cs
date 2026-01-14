using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speedBullet;
    public int damage;

    private Transform target;
    private Collider targetCollider;
    // Set muc tieu cho bullet
    public void SetTarget(Transform _target)
    {
        target = _target;
        targetCollider = target.GetComponent<Collider>();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (target == null || targetCollider == null)
        { 
            Destroy(gameObject);
            return;
        }
        else
        {
            // lay diem gan nhat tren collider cua target
            Vector3 PosHit = targetCollider.ClosestPoint(transform.position);

            transform.position = Vector3.MoveTowards(
                transform.position,
                PosHit,
                speedBullet * Time.deltaTime
                );
        }
    }
    void OnTriggerEnter(Collider other) 
    {
        if(other == targetCollider)
        {
            interfaceHP objHP = other.GetComponent<interfaceHP>();
            if (objHP != null)
            {
                objHP.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        


    }
}
