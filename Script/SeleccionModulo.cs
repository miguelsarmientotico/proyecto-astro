using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeleccionModulo : MonoBehaviour
{
    // Start is called before the first frame update
    //public ControlInteractivo botonIzquierda;
    //public ControlInteractivo botonDerecho;
    //public bool control;
    public GameObject[] objetoList;
    private int index;

    void Start()
    {
        //objetoList = new GameObject[];

    }
    public void SeleccionarIzquierda()
    {
        objetoList[index].SetActive(false);
        index--;
        if (index < 0)
        {
            index = objetoList.Length - 1;
        }
        objetoList[index].SetActive(true);
    }
    public void SeleccionarDerecha()
    {
        objetoList[index].SetActive(false);
        index++;
        if (index == objetoList.Length)
        {
            index = 0;
        }
        objetoList[index].SetActive(true);
    }

    // Update is called once per frame
   /* void Update()
    {


        if (botonIzquierda.pulsado && control)
        {
            objetoList[index].SetActive(false);
            index--;
            if (index < 0)
            {
                index = objetoList.Length - 1;
            }
            objetoList[index].SetActive(true);
            control = false;
        }
        if (botonDerecho.pulsado && control)
        {           
            objetoList[index].SetActive(false);
            index++;
            if (index == objetoList.Length)
            {
                index = 0;
            }
            objetoList[index].SetActive(true);
            control = false;
        }
    }*/
}
