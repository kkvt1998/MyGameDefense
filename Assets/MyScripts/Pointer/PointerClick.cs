using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointerClick : MonoBehaviour
{
    public Camera mainCamera;
    public string targetTag = "Spot";

    private void Awake()
    {
       
        
        if(mainCamera == null)
        {
            mainCamera = Camera.main;   
        }
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            CheckClick();
        }
    }
    void CheckClick()
    {
        //Dung raycast de check va cham
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit))
        {
            Vector3 worldPos = hit.point;

            if (hit.collider.CompareTag(targetTag)) {
                Debug.Log("Hit: " + hit.collider.name + " | Tag: " + hit.collider.tag);
                SpawnTower obj = hit.collider.GetComponent<SpawnTower>();
                if (obj == null) return;
                if(SpawnTower.isClearMode)
                {
                    obj.DestroyTower();
                    return;
                }
                else
                {
                    obj.SpawnTheTower();
                }

            }
            else
            {
                Debug.Log("Click vao vi tri" + worldPos);
            }
            
        }
    }
}
