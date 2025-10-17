using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PasarEscenTimeLine : MonoBehaviour
{
    // Start is called before the first frame update
    public string scena;

    void Start()
    {
        SceneManager.LoadScene(scena);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
