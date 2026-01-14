using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Btn_SpawnTower : MonoBehaviour
{
    public Button btn_spawnTower1;
    public Button btn_spawnTower2;
    public Button btn_clearTower;

    public GameObject tower1Prefab;
    public GameObject tower2Prefab;

    public Color normalColor = Color.white;
    public Color selectColor = Color.blue;

    private Button currentBtn;
    
    // Start is called before the first frame update
    
    void Start()
    {

        SetButtonColor(btn_spawnTower1, normalColor);
        SetButtonColor(btn_spawnTower2, normalColor);
        SetButtonColor(btn_clearTower, normalColor);

        btn_spawnTower1.onClick.AddListener(SelectButton1);
        btn_spawnTower2.onClick.AddListener(SelectButton2);
        btn_clearTower.onClick.AddListener(SelectButton3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SelectButton1()
    {
        SelectButton(btn_spawnTower1);
        SpawnTower.isClearMode = false;
        SpawnTower.towerPrefab = tower1Prefab;
    }
    void SelectButton2()
    {
        SelectButton(btn_spawnTower2);
        SpawnTower.isClearMode = false;
        SpawnTower.towerPrefab = tower2Prefab;

    }
    void SelectButton3()
    {
        SelectButton(btn_clearTower);
        SpawnTower.isClearMode = true;
        SpawnTower.towerPrefab = null;
    }
    void SelectButton(Button btn)
    {
        if(currentBtn != null)
        {
            SetButtonColor(currentBtn, normalColor);
        }
        currentBtn = btn;
        SetButtonColor(currentBtn, selectColor);
    }
    void SetButtonColor(Button btn, Color color)
    {
        btn.GetComponent<Image>().color = color;
    }
}
