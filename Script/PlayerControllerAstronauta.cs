using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerAstronauta : MonoBehaviour
{
    public float horizontalMove;
    public float verticalMove;
    private Vector3 playerInput;
    private Vector3 movePlayer;
    public CharacterController player;
    public float playerspeed;
    public Camera mainCamara;
    private Vector3 camForward;
    private Vector3 camRight;
    public ElementoInteractivo botonArriba;
    public ElementoInteractivo botonAbajo;
    public ElementoInteractivo botonIzquierda;
    public ElementoInteractivo botonDerecha;

    // Start is called before the first frame update
    void Start()
    {
        player = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (botonArriba.pulsado)
        {
            verticalMove = 1;
        } else if (botonAbajo.pulsado)
        {
            verticalMove = -1;
        } else if (botonIzquierda.pulsado)
        {
            horizontalMove = -1;
        } else if (botonDerecha.pulsado)
        {
            horizontalMove = 1;
        }
        else
        {
            horizontalMove = Input.GetAxis("Horizontal");
            verticalMove = Input.GetAxis("Vertical");

        }
        
        playerInput = new Vector3(horizontalMove, 0, verticalMove);
        playerInput = Vector3.ClampMagnitude(playerInput, 1);
        camDirection();
        movePlayer = playerInput.x * camRight + playerInput.z * camForward;
        //movePlayer = playerInput.x * gameObject.transform.position + playerInput.z * gameObject.transform.position;

        player.transform.LookAt(player.transform.position + movePlayer);

        player.Move(movePlayer * playerspeed * Time.deltaTime);


    }

    void camDirection()
    {
        camForward = mainCamara.transform.forward;
        camRight = mainCamara.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward = camForward.normalized;
        camRight = camRight.normalized;
    }
}
