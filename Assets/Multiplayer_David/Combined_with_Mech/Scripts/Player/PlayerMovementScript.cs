using Newtonsoft.Json;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementScript : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 5f;

    [Header("Camera")]
    private GameObject cameraTransform;

    [SerializeField]
    private PlayerAnimationController animationController;

    private Vector3 lookDir;
    private Vector3 move;
    private Rigidbody rb;

    private MasterManager masterManager;

    void Awake()
    {
        masterManager = FindAnyObjectByType<MasterManager>();

        if (animationController == null)
        {
            animationController =
                GetComponentInChildren<PlayerAnimationController>();
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;

        cameraTransform = GameObject.Find("Main Camera");
    }

    void Update()
    {
        if (!IsOwner)
        {
            return;
        }

        PlayerMoveWalk();

        UpdateMovementAnimation();
    }

    void FixedUpdate()
    {
        if (!IsOwner)
        {
            return;
        }
        
        PlayerWalk2();
        PlayerRotate();
    }

    private void PlayerMoveWalk()
    {
        //Movement
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Get camera directions
        Vector3 cameraForward = cameraTransform.transform.forward;
        Vector3 cameraRight = cameraTransform.transform.right;

        // Ignore vertical camera angle
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        // Calculate movement relative to camera
        move = (cameraForward * vertical + cameraRight * horizontal).normalized;

        if (move.sqrMagnitude > 0.01f)
        {
            lookDir = move;
            SoundManager.PlaySound(
                Sound.PlayerMove,
                masterManager.audioDatabaseSO,
                gameObject);
        }
    }

    private void PlayerWalk2()
    {
        Vector3 targetvelocity = move * moveSpeed;

        rb.linearVelocity = new Vector3(targetvelocity.x, rb.linearVelocity.y, targetvelocity.z);
    }

    private void PlayerRotate()
    {
        if (lookDir.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(lookDir);

        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
    }

    private void UpdateMovementAnimation()
    {
        if (animationController == null)
            return;

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float normalizedSpeed = moveSpeed > 0f
            ? Mathf.Clamp01(velocity.magnitude / moveSpeed)
            : 0f;

        animationController.SetMovement(Input.GetKey(KeyCode.T) ? 1f : normalizedSpeed);
    }
}
