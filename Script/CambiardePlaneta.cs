using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CambiardePlaneta : MonoBehaviour
{
    // Start is called before the first frame update
    public bool estado;
    public Transform personaje;
    public ActivarCambio cambio;

    void Start()
    {
        estado = false;
        personaje.GetComponent<Transform>();
        cambio = GetComponent<ActivarCambio>();
        
    }
    public void viajarPlaneta()
    {
        cambio.enabled = true;
    }
    public void estoyMirandoAlcuerpo()
    {
        estado = true;
    }
    public void estoyAfueradelCuerpo()
    {
        estado = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") && estado)
        {
            viajarPlaneta();
        }
        
    }
}
