using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;     // The player
    public float SmoothSpeed = 0.125f;
    public Vector3 Offset;       // Adjust in Inspector

    void FixedUpdate()
    {
        if (Target == null) return;

        Vector3 desiredPosition = Target.position + Offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, SmoothSpeed);
        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    }
}