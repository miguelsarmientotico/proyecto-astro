using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControlInteractivo : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool pulsado;
    //public Animator anim;
    public void Start()
    {
        //anim.GetComponent<Animator>();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        pulsado = true;        
        // throw new System.NotImplementedException();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pulsado = false;
        // throw new System.NotImplementedException();
    }
}
