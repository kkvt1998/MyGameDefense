using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 0.5f;
    public Transform[] Waypoints;

    private int currentIndex = 0;
    private EnemyHealth enemyHealth;
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        if (Waypoints.Length > 0) {
            Debug.Log("Done");

        }
    }
    void Update()
    {
        if (enemyHealth != null && enemyHealth.IsDead) return;
        Move();
    }
    public void Move()
    {
        //neu chua gan waypoint
        if (Waypoints.Length == 0)
        {
            Debug.Log("Object chua duoc gan waypoints");
        }
        else
        {
            // khai bao diem muc tieu tiep theo can huong toi
            Transform target = Waypoints[currentIndex];
            // tinh vecto huong tu vi tri hien tai den muc tieu tiep theo
            Vector3 direction = target.position - transform.position;
            direction.Normalize();// giu lai huong di chuyen
            // Xoay doi tuong theo huong di chuyen
            Quaternion rotationTarget = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotationTarget, 10 * Time.deltaTime);
            // di chuyen doi tuong
            transform.position += direction * speed * Time.deltaTime;
            // Khi toi gan waypoint tiep theo
            float distance = Vector3.Distance(transform.position, target.position);
            if (distance < 0.1f)
            {
                // tang Index den waypoint tiep theo
                currentIndex++;
                if (currentIndex >= Waypoints.Length)
                {
                    //Xoa duong di
                    Destroy(gameObject);
                }
            }
        }

    } 
}
