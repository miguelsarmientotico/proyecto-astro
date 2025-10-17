using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PasarEscenaVR : MonoBehaviour
{

    public string nombre; 
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void pasarEscena()
    {
        SceneManager.LoadScene(nombre);
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            pasarEscena();
        }
        
    }
}
