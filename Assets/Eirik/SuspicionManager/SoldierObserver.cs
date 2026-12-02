using UnityEngine;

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

    private Mesh visionMesh;

    private float detectionTimer;

    private void Start()
    {
        if (visionMeshFilter == null) return;

        visionMesh = new Mesh();
        visionMesh.name = "Vision Cone";
        visionMesh.MarkDynamic();

        visionMeshFilter.mesh = visionMesh;
    }

    private void Update()
    {
        if (customer == null || suspicionManager == null) return;

        if (customer.Type != CustomerController.CustomerType.Nazi) return;

        detectionTimer += Time.deltaTime;

        if (detectionTimer >= detectionInterval)
        {
            detectionTimer = 0f;

            DetectSuspiciousItems();

            UpdateVisionMesh();
        }
    }

    private void DetectSuspiciousItems()
    {
        if (customer == null || eyePoint == null) return;

        Collider[] nearbyItems = Physics.OverlapSphere(eyePoint.position, observationRange, itemLayer, QueryTriggerInteraction.Collide);
        
        Debug.Log($"Nearby colliders: {nearbyItems.Length}");

        foreach (Collider item in nearbyItems)
        {
            ItemManager itemManager = item.GetComponentInParent<ItemManager>();

            if (itemManager == null) continue;

            //Debug.Log($"Found item: {itemManager.gameObject.name}");

            if (!itemManager.IsSuspicious()) continue;

            Vector3 targetPosition = item.bounds.center;

            //Debug.Log($"Item is suspicious: {itemManager.gameObject.name}");

            if (!IsInFieldOfView(targetPosition)) continue;

            bool hasLineOfSight = HasLineOfSight(targetPosition);

            Debug.DrawLine(eyePoint.position,targetPosition,hasLineOfSight ? Color.green : Color.red,detectionInterval,false);
                
            if (!hasLineOfSight) continue;

            //Debug.Log($"Suspicious item visible: {itemManager.gameObject.name}");
        }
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

    // Generates a visible representation of the soldier's vision.
    private void UpdateVisionMesh()
    {
        if (visionMesh == null || eyePoint == null) return;

        int segments = Mathf.Max(1, visionSegments);

        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        Transform meshTransform = visionMeshFilter.transform;

        vertices[0] = Vector3.zero;

        Vector3 forward = Vector3.ProjectOnPlane(
            eyePoint.forward, Vector3.up).normalized;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -fieldOfView / 2f +
                          fieldOfView / segments * i;

            Vector3 direction =
                Quaternion.AngleAxis(angle, Vector3.up) * forward;

            float distance = observationRange;

            // Shorten the cone if an obstacle blocks vision.
            if (Physics.Raycast(
                eyePoint.position,
                direction,
                out RaycastHit hit,
                observationRange,
                obstacleLayer,
                QueryTriggerInteraction.Ignore))
            {
                distance = hit.distance;
            }

            Vector3 endPoint = eyePoint.position + direction * distance;

            // Project the vertex onto the floor.
            endPoint.y = meshTransform.position.y;

            vertices[i + 1] =
                meshTransform.InverseTransformPoint(endPoint);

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