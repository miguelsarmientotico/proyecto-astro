using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnSelectOptionAnimation : MonoBehaviour
{
    public Animator anima;

    // Start is called before the first frame update
    void Start()
    {
        anima.GetComponent<Animator>();
    }

    public void onSelectAnimatio()
    {
        anima.SetTrigger("expandir");
    }
    public void offSelectAnimatio()
    {
        anima.SetTrigger("recoger");
    }

    // Update is called once per frame

}
