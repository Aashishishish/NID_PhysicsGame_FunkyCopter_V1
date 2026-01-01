using UnityEngine;

public class BossBehavior : MonoBehaviour
{
    public GameObject bossExplosionVFX;

    [Header("Shake Settings")]
    public float rumbleIntensity = 0.2f;   // Low constant shake
    public float explosionIntensity = 1.5f; // Violent death shake
    public float explosionDuration = 0.6f;

    private CameraFollow camScript;

    void Start()
    {
        // 1. Find Camera Script
        if (Camera.main != null)
        {
            camScript = Camera.main.GetComponent<CameraFollow>();
        }

        // 2. Start the Rumble immediately
        if (camScript != null)
        {
            camScript.StartConstantShake(rumbleIntensity);
        }

        // Start the 7.4-second countdown
        Invoke("Explode", 7.4f);
    }

    void Explode()
    {
        if (bossExplosionVFX != null)
        {
            Instantiate(bossExplosionVFX, transform.position, Quaternion.identity);
        }
        
        // --- TRIGGER SHAKE LOGIC ---
        if (camScript != null)
        {
            // 1. Stop the low rumble
            camScript.StopConstantShake();

            // 2. Trigger the violent explosion shake
            camScript.TriggerShake(explosionDuration, explosionIntensity);
        }
        // ---------------------------

        // This destroys the Boss object
        Destroy(gameObject);
    }

    // Safety Check: If the object is destroyed by something else, ensure rumble stops
    void OnDestroy()
    {
        if (camScript != null)
        {
            camScript.StopConstantShake();
        }
    }
}