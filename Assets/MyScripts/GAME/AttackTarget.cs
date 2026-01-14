using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackTarget : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    private Transform target;
    public float fireRate = 1f;
    private float fireTimer;

    public AudioClip shootSfx;

    public int damage;
    // Start is called before the first frame update
    public void SetTarget(Transform _target)
    {
        target = _target;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            SpawnBullet();
            fireTimer = fireRate;
        }
    }
    
    void SpawnBullet()
    {
        AudioManager.instance.PlaySfx(shootSfx, 1f);
        GameObject obj = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet bulletSpawn = obj.GetComponent<Bullet>();
        bulletSpawn.SetTarget(target);
        bulletSpawn.damage = damage;

        //Destroy(bullet, 2f);
    }
    public void ClearTarget()
    {
        target = null;
    }
}
