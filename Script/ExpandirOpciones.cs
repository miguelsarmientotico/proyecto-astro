using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpandirOpciones : MonoBehaviour
{
    // Start is called before the first frame update
    public Animator animacion;



    void Start()
    {
        animacion.GetComponent<Animator>();
    }

    public void Expandir()
    {
        animacion.SetBool("expandir",true);
        animacion.SetBool("ocultar", false);
    }
    public void Ocultar()
    {
        animacion.SetBool("ocultar", true);
        animacion.SetBool("expandir", false);
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
