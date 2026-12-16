using UnityEngine;

public class CustomerAnimationTester : MonoBehaviour
{
    [SerializeField]
    private CustomerAnimationController animationController;

    [Range(0f, 1f)]
    public float testSpeed;

    private void Awake()
    {
        if (animationController == null)
            animationController =
                GetComponent<CustomerAnimationController>();
    }

    private void Update()
    {
        if (animationController != null)
            animationController.SetMovement(testSpeed);
    }
}