using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeleccionarOpcionBase : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject objeto1;
    public GameObject objeto2;
    public GameObject objeto3;
    public GameObject objeto4;
    //public GameObject objeto3;

    void Start()
    {
        objeto1.GetComponent<GameObject>();
        objeto2.GetComponent<GameObject>();
        objeto3.GetComponent<GameObject>();
        objeto4.GetComponent<GameObject>();
        //objeto3.GetComponent<GameObject>();
    }   

    public void cambiardeOpcion()
    {
        //Debug.Log("aaaaa");
        objeto1.SetActive(true);
        //objeto1.AddComponent<CanvasGroup>().alpha = 1;
        //objeto2.AddComponent<CanvasGroup>().alpha = (float)0.4;
        objeto2.SetActive(false);
        objeto3.SetActive(false);
        objeto4.SetActive(false);
        // objeto1.SetActive(false);
    }


    // Update is called once per frame
    

}
