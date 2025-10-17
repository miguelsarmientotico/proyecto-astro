using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class VRNoThanks : MonoBehaviour
{

    
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DesactivarVR("none"));
    }
    public  IEnumerator DesactivarVR(string NOVR)
    {
        XRSettings.LoadDeviceByName(NOVR);
        yield return null;
        XRSettings.enabled = false;
    }

   
}
