using UnityEngine;

public class RoadFollower : MonoBehaviour
{
    public BezierCurve road;

    [Header("Movement")]
    public float speed = 10f;
    public bool loop = true;

    private float distanceTravelled;

    private void Update()
    {
        if (road == null || road.sampledPoints.Count < 2)
            return;

        distanceTravelled += speed * Time.deltaTime;

        var points = road.sampledPoints;

        float totalLength = GetTotalLength(points);

        if (loop)
        {
            distanceTravelled %= totalLength;
        }
        else
        {
            distanceTravelled = Mathf.Min(distanceTravelled, totalLength);
        }

        Vector3 splinePos = GetPointAtDistance(points, distanceTravelled);
        Vector3 forward = GetForwardAtDistance(points, distanceTravelled);

        // Snap to road mesh
        Vector3 rayOrigin = splinePos + Vector3.up * 5f;

        Vector3 position = splinePos;

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 20f))
        {
            position = hit.point + Vector3.up * 0.1f;
        }

        transform.position = position;

        if (forward != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(forward);
        }
    }

    float GetTotalLength(System.Collections.Generic.List<Vector3> points)
    {
        float length = 0f;

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[(i + 1) % points.Count];

            length += Vector3.Distance(a, b);
        }

        return length;
    }

    Vector3 GetPointAtDistance(System.Collections.Generic.List<Vector3> points, float distance)
    {
        float travelled = 0f;

        for (int i = 0; i < points.Count; i++)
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

        return points[0];
    }

    Vector3 GetForwardAtDistance(System.Collections.Generic.List<Vector3> points, float distance)
    {
        float travelled = 0f;

        for (int i = 0; i < points.Count; i++)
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
