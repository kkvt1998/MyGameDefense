using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class SpawnTower : MonoBehaviour
{
    public GameObject towerPrefab1;
    public GameObject towerPrefab2;
    public AudioClip spawnTowerSfx;

    private GameObject currentTower;
    public static GameObject towerPrefab;
    public static SpawnTower selectedTowerPrefab;
    private Renderer rend;

    public static bool isClearMode = false;
    // Start is called before the first frame update
    private void Awake()
    {
        rend = GetComponent<Renderer>();
        rend.material = new Material(rend.material);
    }
    public void SpawnTheTower()
    {
        if (isClearMode)
        {
            DestroyTower();
            return;
        }
        // Neu chua co prefab thi canh bao
        if (towerPrefab == null)
        {
            Debug.Log("Chua them Tower Prefab");
            return;
        }
        // Khong cho spawn ra tower nhieu lan
        if (currentTower != null)
        {
            Debug.Log("Tower da ton tai");
            return;
        }
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.Log("Object khong co collider");
        }
        // lay vi tri tren mat object duoc click
        Vector3 spawnPos = col.bounds.center;
        spawnPos.y = col.bounds.max.y;
        // tao tower
        AudioManager.instance.PlaySfx(spawnTowerSfx, 1f);

        currentTower = Instantiate(towerPrefab, spawnPos, Quaternion.identity);
        // gan tower duoc chon la con cua object duoc click
        currentTower.transform.SetParent(transform);
        // doi mau khi tao tower thanh cong
        rend.material.color = Color.green;
        // sau khi spawn se bao thanh cong
        Debug.Log("Spawn thanh cong tai vi tri " + spawnPos);

        // Khi Tower bi pha huy
        TowerHealth th = currentTower.GetComponent<TowerHealth>();
        if (th != null)
        {
            th.spawnSpot = this;
        } 
    }
    public void DestroyTower()
    {
        if(currentTower != null)
        {
            Destroy(currentTower);
            currentTower = null;
            OnTowerDestroy();
        }
    }
    public void OnTowerDestroy()
    {
        currentTower = null;
        if (rend != null)
        {
            rend.material.color = Color.red;
        }
    }

}
