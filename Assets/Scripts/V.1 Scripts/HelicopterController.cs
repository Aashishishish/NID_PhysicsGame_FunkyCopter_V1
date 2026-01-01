using UnityEngine;

//Script For Helicopter Control.

public class HelicopterController : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody rb;
    public Transform helicopterModel; //Slot for the model of the helicopter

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
    private float targetZ; //Helicopter Model Faces towards Z axis so to track Z is needed.
    private float currentRotorSpeed;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>(); //Auto-assign Rigidbody if not set
    }

    void Update()
    {
        // Getting Mouse Position in World Space

        // MOUSE TARGETING

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        Plane gameplayPlane = new Plane(Vector3.right, Vector3.zero);

        float distance;
        if (gameplayPlane.Raycast(ray, out distance))
        {
            Vector3 worldPoint = ray.GetPoint(distance);
            targetZ = worldPoint.z;
        }

        // ROTOR VISUALS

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
        
        //Tail rotor points towards x axis
        
        if (tailRotor != null) 
            tailRotor.Rotate(Vector3.right * currentRotorSpeed * Time.deltaTime);
    }

    void FixedUpdate()
    {
        // PHYSICS LIFT
        if (Input.GetMouseButton(0))
        {
            rb.AddForce(Vector3.up * liftForce);
        }

        // HORIZONTAL MOVEMENT (Z-Axis)

        // Calculate distance on Z axis
        float distanceToTarget = targetZ - rb.position.z;
        
        // Apply force along Z (Forward/Back in world, Left/Right on screen)
        Vector3 horizontalForce = new Vector3(0, 0, distanceToTarget * moveForce);
        rb.AddForce(horizontalForce);

        // VISUAL TILT (Pitch Control)
        float currentForwardSpeed = rb.linearVelocity.z; 
        
        // If we move Forward (+Z), we want to pitch nose down (+X rotation)
        float targetTilt = currentForwardSpeed * tiltAmount;

        // Apply rotation around X-axis
        Quaternion targetRotation = Quaternion.Euler(targetTilt, 0, 0);
        
        helicopterModel.localRotation = Quaternion.Lerp(helicopterModel.localRotation, targetRotation, Time.fixedDeltaTime * tiltSpeed);
    }
}