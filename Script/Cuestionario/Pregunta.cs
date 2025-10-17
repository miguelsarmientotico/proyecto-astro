using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Pregunta 
{
    // Start is called before the first frame update
    [Header("PREGUNTA")]
    [TextArea(2, 10)]
    public string pregunta;
    public string[] altenativas = new string[4];
    [Range(1, 4)]
    public int correcta;   
}
