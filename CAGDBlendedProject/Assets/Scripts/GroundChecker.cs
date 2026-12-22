using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/* [Elizeo Nava]
 * [Created: 11/28/2026]
 * [Updated: 11/28/2026]
 * [This is just to check if the player is grounded.]
 */
public class GroundChecker : MonoBehaviour
{

    [SerializeField] private LayerMask isItPlatform;
    public bool isGrounded;
    private void OnTriggerStay(Collider other)
    {
        isGrounded = other != null && (((1 << other.gameObject.layer) & isItPlatform) != 0);
    }

    private void OnTriggerExit(Collider other)
    {
        isGrounded = false;
    }
}
