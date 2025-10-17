using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoverPosicion : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke("moverLugar",2);
    }
    public void moverLugar()
    {
        transform.position = new Vector3(10, 10, 10);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
