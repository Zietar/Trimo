
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    private float interactionRadius = 1f;
    private LayerMask interactableLayer;

    private void Awake()
    {
        interactableLayer = LayerMask.GetMask("Interactable");
    }

    public void PlayerInteracted(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Collider2D collider = Physics2D.OverlapCircle(transform.position, interactionRadius, interactableLayer);

            if (collider != null && collider.TryGetComponent(out IInteractable interactableObject))
            {
                interactableObject.Interact();
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
