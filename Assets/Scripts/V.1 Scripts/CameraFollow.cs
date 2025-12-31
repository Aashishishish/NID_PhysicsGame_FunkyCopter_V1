using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 

    [Header("Settings")]
    public float smoothTime = 0.25f; 
    public Vector3 offset; 

    [Header("Boundary Limits")]
    // Set these in the Inspector to match the floor and wall positions
    public float minHeight = 2f;    // The lowest Y the camera can go
    public float maxHeight = 20f;   // The highest Y the camera can go
    public float minZ = -15f;       // The furthest 'Left' the camera can go
    public float maxZ = 15f;        // The furthest 'Right' the camera can go

    private Vector3 currentVelocity;

    void Start()
    {
        if (target != null)
        {
            offset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Define where the camera WANTS to be
        Vector3 targetPosition = target.position + offset;

        // 2. Lock the X axis (Depth)
        targetPosition.x = transform.position.x;

    
        
        // 3. Clamp the Y (Vertical) and Z (Horizontal) positions
        // Mathf.Clamp(value, min, max) ensures the value never leaves that range
        targetPosition.y = Mathf.Clamp(targetPosition.y, minHeight, maxHeight);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);



        // 4. Smoothly move camera.
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime );
    }
}