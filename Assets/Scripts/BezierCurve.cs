using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class BezierCurve : MonoBehaviour
{
    [Header("Road Points")]
    public List<BezierCurvePoint> points = new List<BezierCurvePoint>();

    // Points that an object can follow to go along the road
    [HideInInspector]
    public List<Vector3> sampledPoints = new List<Vector3>();

    [Header("Road Settings")]
    public int resolutionPerSegment = 20;
    public float roadWidth = 4f;
    public float terrainOffset = 0.15f;
    public bool closedLoop = true;

    [Header("Terrain")]
    public LayerMask terrainLayer;

    private Mesh mesh;

    private Vector3[] lastPositions;

    private void Update()
    {
        if (!Application.isPlaying)
        {
            if (HasChanged())
            {
                GenerateRoad();
            }
        }
    }

    bool HasChanged()
    {
        if (points == null || points.Count == 0)
            return false;

        bool changed = false;

        if (lastPositions == null || lastPositions.Length != points.Count * 2)
        {
            lastPositions = new Vector3[points.Count * 2];
            changed = true;
        }

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 pos = points[i].transform.position;
            Vector3 handle = points[i].handleOut;

            int index = i * 2;

            if (lastPositions[index] != pos ||
                lastPositions[index + 1] != handle)
            {
                lastPositions[index] = pos;
                lastPositions[index + 1] = handle;

                changed = true;
            }
        }

        return changed;
    }

    void GenerateRoad()
    {
        if (points.Count < 2)
            return;

        mesh = new Mesh();
        mesh.name = "Road";

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        sampledPoints = GenerateCurvePoints();
        List<Vector3> curvePoints = sampledPoints;

        float totalDistance = 0f;

        for (int i = 0; i < curvePoints.Count; i++)
        {
            Vector3 center = curvePoints[i];

            Vector3 forward;

            if (i < curvePoints.Count - 1)
                forward = (curvePoints[i + 1] - center).normalized;
            else
                forward = (center - curvePoints[i - 1]).normalized;

            Vector3 left = Vector3.Cross(Vector3.up, forward).normalized;

            Vector3 leftPos = center - left * roadWidth * 0.5f;
            Vector3 rightPos = center + left * roadWidth * 0.5f;

            leftPos = SnapToTerrain(leftPos);
            rightPos = SnapToTerrain(rightPos);

            vertices.Add(leftPos);
            vertices.Add(rightPos);

            if (i > 0)
            {
                totalDistance += Vector3.Distance(
                    curvePoints[i - 1],
                    curvePoints[i]
                );
            }

            float uvScale = 0.2f;

            float v = totalDistance * uvScale;

            uvs.Add(new Vector2(0, v));
            uvs.Add(new Vector2(1, v));
        }

        // Generate triangles
        int segmentCount = closedLoop
            ? curvePoints.Count
            : curvePoints.Count - 1;

        for (int i = 0; i < segmentCount; i++)
        {
            int current = i * 2;
            int next = ((i + 1) % curvePoints.Count) * 2;

            triangles.Add(current);
            triangles.Add(next);
            triangles.Add(current + 1);

            triangles.Add(current + 1);
            triangles.Add(next);
            triangles.Add(next + 1);
        }

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, uvs);

        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().sharedMesh = mesh;

        MeshCollider collider = GetComponent<MeshCollider>();
        collider.sharedMesh = null;
        collider.sharedMesh = mesh;
    }

    List<Vector3> GenerateCurvePoints()
    {
        List<Vector3> curve = new List<Vector3>();

        int segmentCount = closedLoop
            ? points.Count
            : points.Count - 1;

        for (int i = 0; i < segmentCount; i++)
        {
            BezierCurvePoint p0 = points[i];
            BezierCurvePoint p1 = points[(i + 1) % points.Count];

            for (int j = 0; j < resolutionPerSegment; j++)
            {
                float t = j / (float)resolutionPerSegment;

                Vector3 point = CalculateBezierPoint(
                    t,
                    p0.transform.position,
                    p0.WorldHandleOut,
                    p1.WorldHandleIn,
                    p1.transform.position
                );

                curve.Add(point);
            }
        }

        return curve;
    }

    Vector3 SnapToTerrain(Vector3 point)
    {
        Ray ray = new Ray(point + Vector3.up * 100f, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, 200f, terrainLayer))
        {
            point.y = hit.point.y + terrainOffset;
        }

        return point;
    }

    Vector3 CalculateBezierPoint(
        float t,
        Vector3 a,
        Vector3 b,
        Vector3 c,
        Vector3 d)
    {
        float u = 1f - t;

        return
            u * u * u * a +
            3f * u * u * t * b +
            3f * u * t * t * c +
            t * t * t * d;
    }
}
