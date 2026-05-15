using UnityEngine;

public class RoadFollower : MonoBehaviour
{
    public BezierCurve road;

    [Header("Movement")]
    public float speed = 10f;
    public bool loop = true;

    [Header("Road Snapping")]
    public LayerMask roadLayer;
    public float rideHeight = 0.5f;
    public float rayHeight = 10f;

    private float distanceTravelled;

    private void Update()
    {
        if (road == null || road.sampledPoints.Count < 2)
            return;

        var points = road.sampledPoints;

        // Move along spline
        distanceTravelled += speed * Time.deltaTime;

        float totalLength = GetTotalLength(points);

        if (loop)
        {
            distanceTravelled %= totalLength;
        }
        else
        {
            distanceTravelled = Mathf.Min(distanceTravelled, totalLength);
        }

        // Get spline position + direction
        Vector3 splinePos = GetPointAtDistance(points, distanceTravelled);
        Vector3 forward = GetForwardAtDistance(points, distanceTravelled);

        // Raycast downward onto road
        Vector3 rayOrigin = splinePos + Vector3.up * rayHeight;

        Vector3 finalPosition = splinePos;

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rayHeight * 2f, roadLayer))
        {
            // Position slightly above surface
            finalPosition = hit.point + hit.normal * rideHeight;

            // Align to road surface
            Quaternion targetRotation =
                Quaternion.LookRotation(forward, hit.normal);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }

        transform.position = finalPosition;
    }

    float GetTotalLength(System.Collections.Generic.List<Vector3> points)
    {
        float length = 0f;

        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[i + 1];

            length += Vector3.Distance(a, b);
        }

        // Only connect last -> first if looping
        if (loop)
        {
            length += Vector3.Distance(
                points[points.Count - 1],
                points[0]
            );
        }

        return length;
    }

    Vector3 GetPointAtDistance(System.Collections.Generic.List<Vector3> points, float distance)
    {
        float travelled = 0f;

        int segmentCount = loop ? points.Count : points.Count - 1;

        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[(i + 1) % points.Count];

            float segmentLength = Vector3.Distance(a, b);

            if (travelled + segmentLength >= distance)
            {
                float t = (distance - travelled) / segmentLength;
                return Vector3.Lerp(a, b, t);
            }

            travelled += segmentLength;
        }

        return points[points.Count - 1];
    }

    Vector3 GetForwardAtDistance(System.Collections.Generic.List<Vector3> points, float distance)
    {
        float travelled = 0f;

        int segmentCount = loop ? points.Count : points.Count - 1;

        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[(i + 1) % points.Count];

            float segmentLength = Vector3.Distance(a, b);

            if (travelled + segmentLength >= distance)
            {
                return (b - a).normalized;
            }

            travelled += segmentLength;
        }

        return Vector3.forward;
    }
}
