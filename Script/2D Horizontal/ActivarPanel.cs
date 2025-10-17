using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivarPanel : MonoBehaviour
{
    public string ByTagName = "none";
    public GameObject[] ArrayToChange = new GameObject[1];
    public void Activar()
    {
        if (!ByTagName.Equals("none"))
        {
            UpdateByTag();
        }
        Debug.Log(ArrayToChange.Length);
        if (ArrayToChange != null)
        {
            for (int i = 0; i <ArrayToChange.Length; i++)
                ArrayToChange[i].SetActive(true);
        }
    }

    private void UpdateByTag()
    {
        ArrayToChange = GameObject.FindGameObjectsWithTag(ByTagName);
    }

    public void desActivar()
    {
        if (!ByTagName.Equals("none"))
        {
            UpdateByTag();
        }
        Debug.Log(ArrayToChange.Length);
        if (ArrayToChange != null)
        {
            for (int i = 0; i < ArrayToChange.Length; i++)
                ArrayToChange[i].SetActive(false);
        }
    }

}
