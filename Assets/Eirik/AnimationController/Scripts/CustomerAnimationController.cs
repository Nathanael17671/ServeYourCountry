
using UnityEngine;

public class CustomerAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Settings")]
    [SerializeField] private float speedDampTime = 0.1f;

    private static readonly int Speed =
        Animator.StringToHash("Speed");

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError(
                "Customer Animator is missing!",
                this
            );
        }
    }

    public void SetMovement(float normalizedSpeed)
    {
        if (animator == null)
            return;

        animator.SetFloat(
            Speed,
            Mathf.Clamp01(normalizedSpeed),
            speedDampTime,
            Time.deltaTime
        );
    }
}
