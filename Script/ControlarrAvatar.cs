using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControlarrAvatar : MonoBehaviour,IPointerDownHandler ,IPointerUpHandler
{
    // Start is called before the first frame update

    public bool pulsado;
    public Animator anim;

    public void Start()
    {
        anim.GetComponent<Animator>();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        pulsado = true;
        anim.SetTrigger("PasarMov");
       // throw new System.NotImplementedException();
    }

    public void OnPointerUp(PointerEventData eventData) 
    {
        pulsado = false;
       // throw new System.NotImplementedException();
    }

}
