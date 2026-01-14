using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Btn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 currentScale;
    void Awake()
    {
        currentScale = transform.localScale;    
    }
    void Update()
    {
   
    }
    // Start is called before the first frame update
    public void OnPointerDown(PointerEventData eventData){
        transform.localScale = currentScale * 0.9f;
    }
    public void OnPointerUp(PointerEventData eventData) 
    {
        transform.localScale = currentScale;
    }
}
