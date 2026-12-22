using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
/* [Elizeo Nava]
 * [Created: 11/27/2026]
 * [Updated: 11/28/2026]
 * [This is the main controller for the player]
 */
public class PlayerController : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction playerMove;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed; 
    [SerializeField] private float jumpSpeed;

    [HideInInspector] public GroundChecker groundCheck;

    private Rigidbody playerRB;
    
    private Vector3 moveDirection;
    private Vector3 playerDir;

    // Start is called before the first frame update
    private void Start()
    {
        playerRB = GetComponent<Rigidbody>();

        groundCheck = transform.Find("GroundCheck").GetComponent<GroundChecker>();

        playerInput = GetComponent<PlayerInput>();

        playerMove = playerInput.actions.FindAction("Movement");
    }

    // Update is called once per frame
    private void Update()
    {
        MovePlayer();
    }
    
    //Movement Inputs
    private void MovePlayer()
    {
        moveDirection = playerMove.ReadValue<Vector3>();
        playerRB.position += new Vector3(moveDirection.x, 0, 0) * moveSpeed * Time.deltaTime;
    }

    //Player Inputs
    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        if (groundCheck.isGrounded == true)
        {
            playerRB.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
        }
        else if (groundCheck.isGrounded == false) return;
    }

}
