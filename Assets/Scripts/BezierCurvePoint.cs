using UnityEngine;

[ExecuteAlways]
public class BezierCurvePoint : MonoBehaviour
{
    public Vector3 handleOut = new Vector3(2, 0, 0);

    // Mirrored handle
    public Vector3 HandleIn => -handleOut;

    public Vector3 WorldHandleOut =>
        transform.position + transform.rotation * handleOut;

    public Vector3 WorldHandleIn =>
        transform.position + transform.rotation * HandleIn;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(transform.position, WorldHandleOut);
        Gizmos.DrawLine(transform.position, WorldHandleIn);

        Gizmos.DrawSphere(WorldHandleOut, 0.2f);
        Gizmos.DrawSphere(WorldHandleIn, 0.2f);
    }
}
