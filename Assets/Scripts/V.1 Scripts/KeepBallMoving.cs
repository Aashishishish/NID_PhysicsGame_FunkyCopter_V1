using UnityEngine;

public class KeepBallMoving : MonoBehaviour
{
    [Header("Settings")]
    public float minHorizontalSpeed = 2f; // Minimum speed required on Z axis
    public float correctionForce = 5f;    // Push strength if stuck
    public float startSpeed = 15f;        // How fast to shoot at the beginning

    private Rigidbody rb;

    void Start()
    {
        // It is good practice in modern Unity to use TryGetComponent to prevent crashes
        if (!TryGetComponent(out rb))
        {
            Debug.LogError("Rigidbody is missing from this object!");
            return;
        }

        // --- NEW: Launch at Start ---
        LaunchBall();
    }

    void LaunchBall()
    {
        // Pick a random direction on Y and Z only (keeping X at 0)
        float randomY = Random.Range(-1f, 1f);
        float randomZ = Random.Range(-1f, 1f);
        Vector3 launchDir = new Vector3(0, randomY, randomZ).normalized;

        // Ensure we don't accidentally get a zero vector
        if (launchDir == Vector3.zero) launchDir = new Vector3(0, 1, 1).normalized;

        rb.AddForce(launchDir * startSpeed, ForceMode.Impulse);
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // UNITY 6 UPDATE: 'velocity' is deprecated. Use 'linearVelocity' instead.
        if (Mathf.Abs(rb.linearVelocity.z) < minHorizontalSpeed)
        {
            // Check direction using linearVelocity
            float pushDirection = (rb.linearVelocity.z > 0) ? 1f : -1f;
            
            if (Mathf.Approximately(rb.linearVelocity.z, 0))
            {
                pushDirection = (Random.value > 0.5f) ? 1f : -1f;
            }

            // Apply the correction force
            rb.AddForce(new Vector3(0, 0, pushDirection * correctionForce));
        }
    }
}