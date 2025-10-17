using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PasarEscena2 : MonoBehaviour
{
    public string nombre;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void Pasar()
    {
        SceneManager.LoadScene(nombre);
    }
}
