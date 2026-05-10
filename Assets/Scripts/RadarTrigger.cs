using UnityEngine;

public class RadarTrigger : MonoBehaviour
{
    [Header("Detection")]
    public Transform target;
    public float detectionRadius;

    [Header("Rotation")]
    public float rotationSpeed;
    public bool lockXZ = true;

    private void Update()
    {
        if (target == null) return;

        float dist = Vector3.Distance(transform.position, target.position);

        if (dist > detectionRadius) return;

        Vector3 direction = target.position - transform.position;

        if (lockXZ) direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
