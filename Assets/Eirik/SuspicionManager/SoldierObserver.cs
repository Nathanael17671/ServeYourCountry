using UnityEngine;
using UnityEngine.Rendering;

public class SoldierObserver : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CustomerController customer;
    [SerializeField] private Transform eyePoint;
    [SerializeField] private SuspicionManager suspicionManager;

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

    [Header("Detection Settings")]
    [SerializeField] private float detectionConfirmationTime = 1f;

    [Header("Detection State")]
    [SerializeField] private float detectionProgress = 0f;

    [Header("Strike Settings")]
    [SerializeField] private float strikeCooldown = 5f;

    [Header("Strike State")]
    [SerializeField] private float strikeCooldownTimer = 0f;
    [SerializeField] private bool hasRegisteredStrike = false;

    public float DetectionProgressNormalized => detectionConfirmationTime > 0f ? Mathf.Clamp01(detectionProgress / detectionConfirmationTime) : 0f;

    private Mesh visionMesh;
    private Material visionMaterial;

    private float detectionTimer;

    private void Start()
    {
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
        if (customer == null || suspicionManager == null) return;

        if (customer.Type != CustomerController.CustomerType.Nazi) return;

        UpdateStrikeCooldown();

        detectionTimer += Time.deltaTime;

        if (detectionTimer >= detectionInterval)
        {
            float elapsedTime = detectionTimer;

            detectionTimer = 0f;

            bool detectedSuspiciousItem = DetectSuspiciousItems();

            UpdateDetectionProgress(detectedSuspiciousItem, elapsedTime);
            UpdateVisionMesh();
            UpdateVisionColor();
        }
    }

    private void UpdateStrikeCooldown()
    {
        strikeCooldownTimer = Mathf.Max(0f, strikeCooldownTimer - Time.deltaTime);
    }

    private void RegisterStrike()
    {
        if (hasRegisteredStrike) return;

        if (strikeCooldownTimer > 0f) return;

        hasRegisteredStrike = true;

        strikeCooldownTimer = strikeCooldown;

        suspicionManager.AddStrike();
    }

    private void UpdateDetectionProgress(bool suspiciousItemVisible, float elapsedTime)
    {
        if (!suspiciousItemVisible)
        {
            hasRegisteredStrike = false;
            detectionProgress = 0f;
            return;
        }

        if (hasRegisteredStrike || strikeCooldownTimer > 0f) return;

        detectionProgress += elapsedTime;
        detectionProgress = Mathf.Min(detectionProgress, detectionConfirmationTime);

        if (detectionProgress >= detectionConfirmationTime)
        {
            RegisterStrike();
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

            Debug.DrawLine(eyePoint.position,targetPosition,hasLineOfSight ? Color.green : Color.red,detectionInterval,false);
                
            if (!hasLineOfSight) continue;

            return true;
        }

        return false;
    }

    private bool IsInFieldOfView(Vector3 targetPosition)
    {
        Vector3 directionToTarget = targetPosition - eyePoint.position;

        float angle = Vector3.Angle(eyePoint.forward, directionToTarget);

        return angle <= fieldOfView / 2f;
    }

    private bool HasLineOfSight(Vector3 targetPosition)
    {
        Vector3 directionToTarget = targetPosition - eyePoint.position;

        float distance = directionToTarget.magnitude;

        return !Physics.Raycast(eyePoint.position, directionToTarget.normalized, distance, obstacleLayer, QueryTriggerInteraction.Ignore);
            
    }

    // Changes the vision cone colour based on detection progress.
    private void UpdateVisionColor()
    {
        if (visionMaterial == null) return;

        Color currentColor = Color.Lerp(normalVisionColor, detectedVisionColor, DetectionProgressNormalized);

        visionMaterial.color = currentColor;
    }

    // Generates a visible representation of the soldier's vision.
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

            // Shorten the cone if an obstacle blocks vision.
            if (Physics.Raycast(eyePoint.position, direction, out RaycastHit hit, observationRange, obstacleLayer, QueryTriggerInteraction.Ignore))
            
            {
                distance = hit.distance;
            }

            Vector3 endPoint = eyePoint.position + direction * distance;

            // Project the vertex onto the floor.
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

        // Observation range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyePoint.position, observationRange);

        // Forward direction
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(
            eyePoint.position,
            eyePoint.forward * observationRange);

        // Field of view boundaries
        Vector3 leftDirection =
            Quaternion.AngleAxis(-fieldOfView / 2f, eyePoint.up)
            * eyePoint.forward;

        Vector3 rightDirection =
            Quaternion.AngleAxis(fieldOfView / 2f, eyePoint.up)
            * eyePoint.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(eyePoint.position, leftDirection * observationRange);
        Gizmos.DrawRay(eyePoint.position, rightDirection * observationRange);
    }
}