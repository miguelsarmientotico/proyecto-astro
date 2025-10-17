using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Master : MonoBehaviour
{
    // Start is called before the first frame update
    public static int currentP;
    public GameObject panelManager;
    public static int grado;
    public static int puntaje;
    public static string nombre;

    GestionarPregunta ma;
    void Start()
    {
        puntaje = 0;
        currentP = 0;
        
    }
    public void instanciarPanelManager()
    {
        GameObject go = Instantiate(panelManager,gameObject.transform);
        GestionarPregunta g = go.GetComponent<GestionarPregunta>();
        g.actualizarPregunta();
    }

}
