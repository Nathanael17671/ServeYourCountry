
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField]
    private PlayerAnimationController animationController;

    private void Awake()
    {
        if (animationController == null)
            animationController =
                GetComponent<PlayerAnimationController>();
    }

    private void Update()
    {
        if (animationController == null)
            return;
        /*
        // Pickup
        if (Input.GetKeyDown(KeyCode.E))
        {
            animationController.PlayPickup();
            animationController.SetCarrying(true);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            animationController.SetCarrying(false);
        }

        // Press interaction
        if (Input.GetKeyDown(KeyCode.Q))
        {
            animationController.PlayInteractPress();
        }

        // Hold interaction
        if (Input.GetKeyDown(KeyCode.Q))
        {
            animationController.SetInteracting(true);
        }

        if (Input.GetKeyUp(KeyCode.Q))
        {
            animationController.SetInteracting(false);
        }

        */
    }
}
