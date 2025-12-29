using UnityEngine;

public class ChaosBall : MonoBehaviour
{
    [Header("Settings")]
    public float chaosAmount = 2.0f; // Strength of random kick on bounce
    public float startSpeed = 15f;   // How fast to shoot at the beginning

    void Start()
    {
        // --- NEW: Launch at Start ---
        Rigidbody rb = GetComponent<Rigidbody>();
        
        // Random YZ direction
        float randomY = Random.Range(-0.5f, 1f); // Bias slightly up (-0.5 to 1) so it doesn't floor instantly
        float randomZ = Random.Range(-1f, 1f);
        
        Vector3 launchDir = new Vector3(0, randomY, randomZ).normalized;
        rb.AddForce(launchDir * startSpeed, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Add chaos on impact
        float randomZ = Random.Range(-1f, 1f);
        Vector3 randomKick = new Vector3(0, 0, randomZ).normalized * chaosAmount;
        GetComponent<Rigidbody>().AddForce(randomKick, ForceMode.Impulse);
    }
}