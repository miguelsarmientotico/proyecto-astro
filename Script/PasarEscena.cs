using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PasarEscena : MonoBehaviour
{
    public string miescena;
    public Escenas cargarEscena;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void LaEscena()
    {
        PantallaDeCarga.Instancia.CargarEscena(miescena.ToString());
        //SceneManager.LoadScene(miescena);
    }
    public enum Escenas
    {
        Escena1,
        Escena2
    }

}
