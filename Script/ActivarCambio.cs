using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivarCambio : MonoBehaviour
{
    public Vector3 posicion;
    public Transform personaje;
    // Start is called before the first frame update
    void Start()
    {
        personaje.transform.position = posicion;
        //new Vector3((float)-14.88, (float)33.05, (float)18.03);
    }
}
