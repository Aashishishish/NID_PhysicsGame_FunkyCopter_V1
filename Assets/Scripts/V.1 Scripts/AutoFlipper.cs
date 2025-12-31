using UnityEngine;
using System.Collections;

public class AutoFlipper : MonoBehaviour
{
    [Header("Joint Settings")]
    public HingeJoint hinge;
    public float hitForce = 45f;      // Target angle when hitting
    public float resetDelay = 0.1f;   // How fast it snaps back down
    
    private JointSpring jointSpring;

    void Start()
    {
        if (hinge == null) hinge = GetComponent<HingeJoint>();
        
        // Initialize the internal spring variable
        jointSpring = hinge.spring;
    }

    // We use OnCollisionEnter so it reacts EXACTLY when the ball touches it
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball") || collision.gameObject.CompareTag("Boss")) // Make sure your ball has the tag "Ball"
        {
            StopAllCoroutines(); // Reset if hit twice quickly
            StartCoroutine(FlipPaddle());
        }
    }

    IEnumerator FlipPaddle()
    {
        // 1. SNAP UP: Change the target position of the spring
        jointSpring.targetPosition = hitForce; 
        hinge.spring = jointSpring; // Apply changes back to the joint

        // 2. WAIT
        yield return new WaitForSeconds(resetDelay);

        // 3. RESET DOWN
        jointSpring.targetPosition = 0f; 
        hinge.spring = jointSpring; // Apply changes back to the joint
    }
}