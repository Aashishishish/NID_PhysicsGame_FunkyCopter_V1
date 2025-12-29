using UnityEngine;

public class HelicopterController : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody rb;
    public Transform helicopterModel; // The child object containing the mesh

    [Header("Rotor Visuals")]
    public Transform mainRotor;
    public Transform tailRotor;
    public float maxRotorSpeed = 1200f;
    public float rotorSpinUpSpeed = 800f;
    public float rotorDecaySpeed = 200f;

    [Header("Physics Settings")]
    public float liftForce = 150f; 
    public float moveForce = 5f;
    public float tiltAmount = 2f;
    public float tiltSpeed = 5f;

    // Internal Variables
    private float targetZ; // CHANGED: We now track Z, not X
    private float currentRotorSpeed;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // --- 1. MOUSE TARGETING (YZ PLANE) ---
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        // CHANGED: Plane is now facing Right (Normal is X-axis), at position 0
        Plane gameplayPlane = new Plane(Vector3.right, Vector3.zero);

        float distance;
        if (gameplayPlane.Raycast(ray, out distance))
        {
            Vector3 worldPoint = ray.GetPoint(distance);
            targetZ = worldPoint.z; // We only care about the Z position now
        }

        // --- 2. ROTOR VISUALS ---
        if (Input.GetMouseButton(0))
        {
            currentRotorSpeed = Mathf.MoveTowards(currentRotorSpeed, maxRotorSpeed, rotorSpinUpSpeed * Time.deltaTime);
        }
        else
        {
            currentRotorSpeed = Mathf.MoveTowards(currentRotorSpeed, 0f, rotorDecaySpeed * Time.deltaTime);
        }

        if (mainRotor != null) 
            mainRotor.Rotate(Vector3.up * currentRotorSpeed * Time.deltaTime);
        
        // Note: Assuming Tail Rotor axle is along X-axis now due to rotation? 
        // If it spins weirdly, swap Vector3.right to Vector3.forward
        if (tailRotor != null) 
            tailRotor.Rotate(Vector3.right * currentRotorSpeed * Time.deltaTime);
    }

    void FixedUpdate()
    {
        // --- 3. PHYSICS LIFT ---
        if (Input.GetMouseButton(0))
        {
            rb.AddForce(Vector3.up * liftForce);
        }

        // --- 4. HORIZONTAL MOVEMENT (Z-Axis) ---
        // CHANGED: Calculate distance on Z axis
        float distanceToTarget = targetZ - rb.position.z;
        
        // Apply force along Z (Forward/Back in world, Left/Right on screen)
        Vector3 horizontalForce = new Vector3(0, 0, distanceToTarget * moveForce);
        rb.AddForce(horizontalForce);

        // --- 5. VISUAL TILT (Pitching) ---
        // CHANGED: We read Z velocity
        float currentForwardSpeed = rb.linearVelocity.z; 
        
        // If we move Forward (+Z), we want to pitch nose down (+X rotation)
        float targetTilt = currentForwardSpeed * tiltAmount;

        // Apply rotation around X-axis
        Quaternion targetRotation = Quaternion.Euler(targetTilt, 0, 0);
        
        helicopterModel.localRotation = Quaternion.Lerp(helicopterModel.localRotation, targetRotation, Time.fixedDeltaTime * tiltSpeed);
    }
}