using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, interfaceHP
{
    [Header("Health")]
    public float maxHP = 100f;
    private float currentHP;
    public bool IsDead { get; private set; } = false;

    [Header("HP Bar")]
    public HealthBarUI hpBar;

    [Header("Animation")]
    private Animator animator;

    private SpawnEnemy spawnEnemy;
    public AudioClip hitsfx;
    public AudioClip deadsfx;
    public GameObject hitVfx;
    public Transform hitPosition;
    public Transform GetTransform() => transform;

    private void Start()
    {
        animator = GetComponent<Animator>();
        currentHP = maxHP;
        if(hpBar != null)
        {
            hpBar.UpdateHP(currentHP, maxHP);
        }
        else
        {
            Debug.Log("Enemy chua co thanh HP");
        }
    }
    public void SetSpawner(SpawnEnemy _spawnEnemy)
    {
        spawnEnemy = _spawnEnemy;
    }
    public void TakeDamage(float damage)
    {
        if (IsDead) return;
        currentHP -= damage;
        AudioManager.instance.PlaySfx(hitsfx, 0.5f);
        VfxManager.instance.PlayVfx(hitVfx, hitPosition.position);
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        if (hpBar != null)
        {
            hpBar.UpdateHP(currentHP, maxHP);
        }
        if(currentHP <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        if(IsDead) return;
        IsDead = true;
        animator.SetBool("Death", true);
        AudioManager.instance.PlaySfx(deadsfx, 1f);

        if (spawnEnemy != null)
        {
            spawnEnemy.EnemyDead();
        }
        Destroy(gameObject, 2f);
    }

}