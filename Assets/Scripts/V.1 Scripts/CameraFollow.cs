using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Drag your "Player Character" here

    [Header("Settings")]
    public float smoothTime = 0.25f; // Lower = Snappier, Higher = Lazier
    public Vector3 offset; // The distance between camera and heli

    // Internal velocity variable used by SmoothDamp
    private Vector3 currentVelocity;

    void Start()
    {
        // If no offset is set in Inspector, calculate it based on current positions
        if (target != null)
        {
            offset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Define where the camera WANTS to be
        // We maintain the initial offset relative to the player
        Vector3 targetPosition = target.position + offset;

        // 2. Lock the X axis (Depth)
        // This ensures the camera never zooms in/out, keeping the 2.5D view fixed.
        // We force the camera to stay at its original X position.
        targetPosition.x = transform.position.x;

        // 3. Smoothly move from current position to target position
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            targetPosition, 
            ref currentVelocity, 
            smoothTime
        );
    }
}