using UnityEngine;

public class WobbleBall : MonoBehaviour
{
    [Header("Settings")]
    public Vector3 offset = new Vector3(0, 0.5f, 0.5f); // The "Lopsided" amount
    public float startSpeed = 15f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        // 1. Set the uneven weight
        rb.centerOfMass = offset;

        // 2. --- NEW: Launch at Start ---
        float randomY = Random.Range(-0.5f, 1f); 
        float randomZ = Random.Range(-1f, 1f);
        
        Vector3 launchDir = new Vector3(0, randomY, randomZ).normalized;
        rb.AddForce(launchDir * startSpeed, ForceMode.Impulse);
    }
}