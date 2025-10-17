using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GestionarPregunta : MonoBehaviour
{
    public Pregunta[] preguntas;
    public static int s;
    public static int numPreguntas;

    public Text[] TextAlternativas;
    public Text TextPregunta;
    // Start is called before the first frame update
    void Start()
    {
        numPreguntas = preguntas.Length;   

    }
    public void actualizarPregunta()
    {
        for (int i=0;i<TextAlternativas.Length;i++)
        {
            TextAlternativas[i].text = preguntas[Master.currentP].altenativas[i];
            //TextAlternativas[i].GetComponent<>
        }
        TextPregunta.text = preguntas[Master.currentP].pregunta;

    }
}
