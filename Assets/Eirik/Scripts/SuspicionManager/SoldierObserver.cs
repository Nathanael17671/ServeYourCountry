using UnityEngine;
using UnityEngine.Rendering;
using Unity.Netcode;

public class SoldierObserver : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private CustomerController customer;
    [SerializeField] private Transform eyePoint;
    [SerializeField] private SuspicionManager suspicionManager;
    [SerializeField] private AudioDatabaseSO audioDatabaseSO;

    [Header("Observation Settings")]
    [SerializeField] private float observationRange = 5f;
    [SerializeField] private float fieldOfView = 90f;
    [SerializeField] private float detectionInterval = 0.2f;
    [SerializeField] private LayerMask itemLayer;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Vision Visualization")]
    [SerializeField] private MeshFilter visionMeshFilter;
    [SerializeField] private int visionSegments = 50;

    [SerializeField] private MeshRenderer visionMeshRenderer;
    [SerializeField] private Color normalVisionColor = new Color(1f, 0.85f, 0f, 0.3f);
    [SerializeField] private Color detectedVisionColor = new Color(1f, 0f, 0f, 0.3f);

    [Header("Looking Settings")]
    [SerializeField] private float maxLookAngle = 60f;
    [SerializeField] private float lookSpeed = 45f;
    [SerializeField] private float minLookInterval = 2f;
    [SerializeField] private float maxLookInterval = 5f;

    [Header("Looking State")]
    [SerializeField] private float targetLookAngle;
    [SerializeField] private float lookTimer;

    [Header("Detection Settings")]
    [SerializeField] private float detectionConfirmationTime = 1f;

    [Header("Detection State")]
    [SerializeField] private float detectionProgress = 0f;

    [Header("Strike Settings")]
    [SerializeField] private float strikeCooldown = 5f;

    [Header("Strike State")]
    [SerializeField] private float strikeCooldownTimer = 0f;
    [SerializeField] private bool hasRegisteredStrike = false;

    private readonly NetworkVariable<float> netTargetLookAngle = new(0f);
    private readonly NetworkVariable<float> netDetectionProgress = new(0f);
    private readonly NetworkVariable<bool> netCanObserve = new(false);

    public float DetectionProgressNormalized => detectionConfirmationTime > 0f ? Mathf.Clamp01(netDetectionProgress.Value / detectionConfirmationTime) : 0f;

    private Mesh visionMesh;
    private Material visionMaterial;
    private Quaternion defaultEyeRotation;

    private float detectionTimer;

private void Start()
    {
        if (eyePoint != null)
        {
            defaultEyeRotation = eyePoint.localRotation;
        }

        if (visionMeshFilter == null) return;

        visionMesh = new Mesh();
        visionMesh.name = "Vision Cone";
        visionMesh.MarkDynamic();

        visionMeshFilter.mesh = visionMesh;

        if (visionMeshRenderer != null)
        {
            visionMaterial = visionMeshRenderer.material;
        }
    }

    private void Update()
    {
        // Server handles logic & timers
        if (IsServer)
        {
            UpdateStrikeCooldown();

            bool canObserve = CanObserve();
            netCanObserve.Value = canObserve;

            if (!canObserve)
            {
                detectionProgress = 0f;
                netDetectionProgress.Value = 0f;
                detectionTimer = 0f;
                hasRegisteredStrike = false;
                targetLookAngle = 0f;
                netTargetLookAngle.Value = 0f;
                lookTimer = 0f;
            }
            else
            {
                if (CanLookAround())
                {
                    lookTimer -= Time.deltaTime;
                    if (lookTimer <= 0f)
                    {
                        ChooseLookDirection();
                    }
                }
                else
                {
                    targetLookAngle = 0f;
                    netTargetLookAngle.Value = 0f;
                    lookTimer = 0f;
                }

                detectionTimer += Time.deltaTime;

                if (detectionTimer >= detectionInterval)
                {
                    float elapsedTime = detectionTimer;
                    detectionTimer = 0f;

                    bool detectedSuspiciousItem = DetectSuspiciousItems();
                    UpdateDetectionProgress(detectedSuspiciousItem, elapsedTime);
                }
            }
        }

        // Host & Clients handle visual rendering and audio
        bool active = netCanObserve.Value;

        if (visionMeshRenderer != null)
        {
            visionMeshRenderer.enabled = active;
        }

        UpdateDetectionSound();

        if (!active) return;

        UpdateLookDirectionVisual();
        UpdateVisionMesh();
        UpdateVisionColor();
    }

    private bool CanObserve()
    {
        if (customer == null || eyePoint == null) return false;

        if (customer.Type != CustomerController.CustomerType.Nazi) return false;

        if (customer.CurrentState == CustomerController.CustomerState.WaitingForServicePoint || 
            customer.CurrentState == CustomerController.CustomerState.Leaving) return false;

        return true;
    }

    private bool CanLookAround()
    {
        if (customer == null) return false;

        if (customer.CurrentState == CustomerController.CustomerState.WaitingInQueue ||
            customer.CurrentState == CustomerController.CustomerState.WaitingToOrder || 
            customer.CurrentState == CustomerController.CustomerState.WaitingForFood)
            return true;

        return false;
    }

    private void ChooseLookDirection()
    {
        targetLookAngle = Random.Range(-maxLookAngle, maxLookAngle);
        netTargetLookAngle.Value = targetLookAngle;
        lookTimer = Random.Range(minLookInterval, maxLookInterval);
    }

    private void UpdateLookDirectionVisual()
    {
        if (eyePoint == null) return;

        Quaternion targetRotation = defaultEyeRotation * Quaternion.Euler(0f, netTargetLookAngle.Value, 0f);
        eyePoint.localRotation = Quaternion.RotateTowards(eyePoint.localRotation, targetRotation, lookSpeed * Time.deltaTime);
    }

    private void UpdateStrikeCooldown()
    {
        strikeCooldownTimer = Mathf.Max(0f, strikeCooldownTimer - Time.deltaTime);
    }

    private void RegisterStrikeServer()
    {
        if (suspicionManager == null) return;
        if (hasRegisteredStrike) return;
        if (strikeCooldownTimer > 0f) return;

        hasRegisteredStrike = true;

        bool strikeRegistered = suspicionManager.AddObservationStrike();

        if (strikeRegistered)
        {
            strikeCooldownTimer = strikeCooldown;
        }
    }

    private void UpdateDetectionProgress(bool suspiciousItemVisible, float elapsedTime)
    {
        if (!suspiciousItemVisible)
        {
            hasRegisteredStrike = false;
            detectionProgress = 0f;
            netDetectionProgress.Value = 0f;
            return;
        }

        if (hasRegisteredStrike || strikeCooldownTimer > 0f) return;

        detectionProgress += elapsedTime;
        detectionProgress = Mathf.Min(detectionProgress, detectionConfirmationTime);
        netDetectionProgress.Value = detectionProgress;

        if (detectionProgress >= detectionConfirmationTime)
        {
            RegisterStrikeServer();
        }
    }

    private bool DetectSuspiciousItems()
    {
        if (customer == null || eyePoint == null) return false;

        Collider[] nearbyItems = Physics.OverlapSphere(eyePoint.position, observationRange, itemLayer, QueryTriggerInteraction.Collide);

        foreach (Collider item in nearbyItems)
        {
            ItemManager itemManager = item.GetComponentInParent<ItemManager>();

            if (itemManager == null) continue;

            if (!itemManager.IsSuspicious()) continue;

            Vector3 targetPosition = item.bounds.center;

            if (!IsInFieldOfView(targetPosition)) continue;

            bool hasLineOfSight = HasLineOfSight(targetPosition);

            Debug.DrawLine(eyePoint.position, targetPosition, hasLineOfSight ? Color.green : Color.red, detectionInterval, false);
                
            if (!hasLineOfSight) continue;

            return true;
        }

        return false;
    }

    private bool IsInFieldOfView(Vector3 targetPosition)
    {
        Vector3 horizontalForward = Vector3.ProjectOnPlane(eyePoint.forward, Vector3.up);
        Vector3 directionToTarget = Vector3.ProjectOnPlane(targetPosition - eyePoint.position, Vector3.up);

        float angle = Vector3.Angle(horizontalForward, directionToTarget);

        return angle <= fieldOfView / 2f;
    }

    private bool HasLineOfSight(Vector3 targetPosition)
    {
        Vector3 directionToTarget = targetPosition - eyePoint.position;

        float distance = directionToTarget.magnitude;

        return !Physics.Raycast(eyePoint.position, directionToTarget.normalized, distance, obstacleLayer, QueryTriggerInteraction.Ignore);
    }

    private void UpdateVisionColor()
    {
        if (visionMaterial == null) return;

        Color currentColor = Color.Lerp(normalVisionColor, detectedVisionColor, DetectionProgressNormalized);

        visionMaterial.color = currentColor;
    }

    private void UpdateVisionMesh()
    {
        if (visionMesh == null || eyePoint == null) return;

        int segments = Mathf.Max(1, visionSegments);

        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        Transform meshTransform = visionMeshFilter.transform;

        vertices[0] = Vector3.zero;

        Vector3 forward = Vector3.ProjectOnPlane(eyePoint.forward, Vector3.up).normalized;
           
        for (int i = 0; i <= segments; i++)
        {
            float angle = -fieldOfView / 2f + fieldOfView / segments * i;
                          
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * forward;
                
            float distance = observationRange;

            if (Physics.Raycast(eyePoint.position, direction, out RaycastHit hit, observationRange, obstacleLayer, QueryTriggerInteraction.Ignore))
            {
                distance = hit.distance;
            }

            Vector3 endPoint = eyePoint.position + direction * distance;
            endPoint.y = meshTransform.position.y;

            vertices[i + 1] = meshTransform.InverseTransformPoint(endPoint);
                
            if (i < segments)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        visionMesh.Clear();
        visionMesh.vertices = vertices;
        visionMesh.triangles = triangles;
        visionMesh.RecalculateNormals();
        visionMesh.RecalculateBounds();
    }

    private void OnDestroy()
    {
        if (visionMesh != null)
            Destroy(visionMesh);

        if (visionMaterial != null)
            Destroy(visionMaterial);
    }

    private void OnDrawGizmos()
    {
        if (eyePoint == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyePoint.position, observationRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(
            eyePoint.position,
            eyePoint.forward * observationRange);

        Vector3 leftDirection = Quaternion.AngleAxis(-fieldOfView / 2f, eyePoint.up) * eyePoint.forward;

        Vector3 rightDirection = Quaternion.AngleAxis(fieldOfView / 2f, eyePoint.up) * eyePoint.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(eyePoint.position, leftDirection * observationRange);
        Gizmos.DrawRay(eyePoint.position, rightDirection * observationRange);
    }

    private void UpdateDetectionSound()
    {
        bool isDetecting =
            netCanObserve.Value &&
            DetectionProgressNormalized > 0f &&
            DetectionProgressNormalized < 1f;

        if (isDetecting)
        {
            SoundManager.PlayLoopingSound(
                Sound.SoldierDetection,
                audioDatabaseSO,
                gameObject);
        }
        else
        {
            SoundManager.StopLoopingSound(
                Sound.SoldierDetection,
                gameObject);
        }
    }

    public override void OnNetworkDespawn()
    {
        SoundManager.StopLoopingSound(
            Sound.SoldierDetection,
            gameObject);
    }

    private void OnDisable()
    {
        SoundManager.StopLoopingSound(
            Sound.SoldierDetection,
            gameObject);
    }
}