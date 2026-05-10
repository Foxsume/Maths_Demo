#if UNITY_EDITOR
using UnityEditor;
#endif

using System.Collections.Generic;
using UnityEngine;

// Used to place various items accross the terrain (for example trees, rocks, etc.)
// Each unique item has its own layer
[ExecuteAlways]
public class PoissonDisc : MonoBehaviour
{
    public List<PoissonParams> layers;

    [Header("Blocking")]
    public LayerMask blockedLayers;
    public float blockedCheckRadius = 1.5f;

    private bool _queued;

    private void Start()
    {
        if (Application.isPlaying)
        {
            ClearChildren();
            GenerateAll();
        }
    }

    private void OnValidate()
    {
        if (!gameObject.activeInHierarchy) return;

#if UNITY_EDITOR
        if (_queued) return;

        _queued = true;

        EditorApplication.delayCall += () =>
        {
            if (this == null) return;

            _queued = false;

            ClearChildren();
            GenerateAll();
        };
#endif
    }

    void GenerateAll()
    {
        foreach (var layer in layers)
        {
            GenerateLayer(layer);
        }
    }

    void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

#if UNITY_EDITOR
            if (!Application.isPlaying)
                DestroyImmediate(child.gameObject);
            else
#endif
                Destroy(child.gameObject);
        }
    }

    void GenerateLayer(PoissonParams layer)
    {
        List<Vector2> points = GeneratePoints(layer);

        foreach (var point in points)
        {
            Vector3 rayOrigin = new Vector3(point.x, 100f, point.y);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 200f))
            {
                Quaternion rotation =
                    Quaternion.FromToRotation(Vector3.up, hit.normal);

                Instantiate(layer.prefab, hit.point, rotation, transform);
            }
        }
    }

    List<Vector2> GeneratePoints(PoissonParams p)
    {
        float cellSize = p.radius / Mathf.Sqrt(2);

        int[,] grid = new int[
            Mathf.CeilToInt(p.regionSize.x / cellSize),
            Mathf.CeilToInt(p.regionSize.y / cellSize)
            ];

        List<Vector2> points = new List<Vector2>();
        List<Vector2> spawnPoints = new List<Vector2>();

        spawnPoints.Add(p.regionSize / 2);

        while (spawnPoints.Count > 0)
        {
            int spawnIndex = Random.Range(0, spawnPoints.Count);
            Vector2 spawnCenter = spawnPoints[spawnIndex];

            bool accepted = false;

            for (int i = 0; i < p.rejectionSamples; i++)
            {
                float angle = Random.value * Mathf.PI * 2;
                Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                Vector2 candidate = spawnCenter + dir * Random.Range(p.radius, 2 * p.radius);

                if (IsValid(candidate, p, cellSize, points, grid))
                {
                    points.Add(candidate);
                    spawnPoints.Add(candidate);

                    grid[
                        (int)(candidate.x / cellSize),
                        (int)(candidate.y / cellSize)
                        ] = points.Count;

                    accepted = true;
                    break;
                }

            }
            if (!accepted)
            {
                spawnPoints.RemoveAt(spawnIndex);
            }
        }
        return points;
    }

    bool IsValid(Vector2 candidate, PoissonParams p, float cellSize, List<Vector2> points, int[,] grid)
    {
        if (candidate.x >= 0 && candidate.x < p.regionSize.x &&
            candidate.y >= 0 && candidate.y < p.regionSize.y)
        {
            int cellX = (int)(candidate.x / cellSize);
            int cellY = (int)(candidate.y / cellSize);

            int searchStartX = Mathf.Max(0, cellX - 2);
            int searchEndX = Mathf.Min(cellX + 2, grid.GetLength(0) - 1);
            int searchStartY = Mathf.Max(0, cellY - 2);
            int searchEndY = Mathf.Min(cellY + 2, grid.GetLength(1) - 1);

            for (int x = searchStartX; x <= searchEndX; x++)
            {
                for (int y = searchStartY; y <= searchEndY; y++)
                {
                    int pointIndex = grid[x, y] - 1;

                    if (pointIndex != -1)
                    {
                        float dist = (candidate - points[pointIndex]).sqrMagnitude;

                        if (dist < p.radius * p.radius)
                            return false;
                    }
                }
            }

            // Reject points near roads
            Vector3 rayOrigin = new Vector3(candidate.x, 100f, candidate.y);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 200f))
            {
                if (Physics.CheckSphere(
                    hit.point,
                    blockedCheckRadius,
                    blockedLayers))
                {
                    return false;
                }
            }
            return true;
        }
        return false;
    }
}

// The parameters for layers
[System.Serializable]
public class PoissonParams
{
    public float radius = 5f;           // Minimum distance between points
    public int rejectionSamples = 30;   // Attempts before giving up
    public Vector2 regionSize;          // Area to fill
    public GameObject prefab;           // Object to spawn
    public int seed = 0;                // Random seed for reproducibility
}
