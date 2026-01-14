using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerHealth : MonoBehaviour,interfaceHP
{
    [Header("Health")]
    public float maxHP = 100f;
    private float currentHP;
    public bool IsDead { get; private set; } = false;

    public Transform GetTransform() => transform;


    [Header("HP Bar")]
    public HealthBarUI hpBar;

    [HideInInspector]
    public SpawnTower spawnSpot;
    public AudioClip destroyedSfx;
    private void Start()
    {
        currentHP = maxHP;
        if (hpBar != null)
        {
            hpBar.UpdateHP(currentHP, maxHP);
        }
        else
        {
            Debug.Log("Tower chua co thanh HP");
        }
    }
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        if (hpBar != null)
        {
            hpBar.UpdateHP(currentHP, maxHP);
        }
        if (currentHP <= 0)
        {
            DestroyTower();
        }
    }
    void DestroyTower()
    {
        IsDead = true;
        if (spawnSpot != null) 
        {
            spawnSpot.OnTowerDestroy();
        }
        AudioManager.instance.PlaySfx(destroyedSfx, 1f);
        Destroy(gameObject);
    }
}
