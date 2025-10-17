using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollBarEscena : MonoBehaviour
{
    public GameObject game;
    // Start is called before the first frame update
    void Start()
    {
        game.GetComponent<GameObject>();
    }

    public void cambiarEscena()
    {
        game.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
