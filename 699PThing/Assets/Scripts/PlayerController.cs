using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
/* [Elizeo Nava]
 * [Created: 11/27/2026]
 * [Updated: 11/27/2026]
 * [This is the main controller for the player]
 */
public class PlayerController : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction playerMove;

    [SerializeField] private float moveSpeed, jumpSpeed;
    private Transform orientation;
    private Rigidbody playerRB;

    private Vector3 moveDirection;

    // Start is called before the first frame update
    private void Start()
    {
        playerRB = GetComponent<Rigidbody>();
        orientation = GetComponent<Transform>();
        playerInput = GetComponent<PlayerInput>();

        playerMove = playerInput.actions.FindAction("Movement");
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        MovePlayer();
    }
    
    //Movement Inputs
    private void MovePlayer()
    {
        moveDirection = playerMove.ReadValue<Vector3>();
        playerRB.position += new Vector3(moveDirection.x, 0, moveDirection.z) * moveSpeed * Time.deltaTime;
    }

    //Player Inputs
    public void Jump()
    {

    }
}
