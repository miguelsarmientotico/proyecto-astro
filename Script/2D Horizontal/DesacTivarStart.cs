using UnityEngine;
using UnityEngine.Playables;

public class DesacTivarStart : MonoBehaviour
{
    // Start is called before the first frame update
   // public GameObject objecto;
    public PlayableDirector active;
    void Start()
    {
        
    }

    public void Activar()
    {
        // if (active.isActiveAndEnabled)
        //{
        active.GetComponent<PlayableDirector>().enabled = true;
        Invoke("Desavilitar",15);
        //}
    }
    
    public void Desavilitar()
    {
        Debug.Log("Entre");
        active.GetComponent<PlayableDirector>().enabled = false;
    }
    // Update is called once per frame
    void Update()
    {
       /* if (active.GetComponent<PlayableDirector>().isActiveAndEnabled)
        {
            active.GetComponent<PlayableDirector>().enabled = false;
        }*/
        
    }
}
