using UnityEngine;

public class BallExplosion : MonoBehaviour
{
    [Header("Visual Effects")]
    public GameObject explosionEffect; 

    [Header("Audio Effects")] // --- NEW SLOT ---
    public AudioClip explosionSound;
    // --------------------------

    void OnCollisionEnter(Collision collision)
    {
        // Checking for "Ball", your specific Player tag, or "Boss"
        if (collision.gameObject.CompareTag("Ball") || 
            collision.gameObject.CompareTag("Player for Ball Explosion") || 
            collision.gameObject.CompareTag("Boss"))
        {
            ReportExplosion();
            Explode();
        }
    }

    void ReportExplosion()
    {
        // Find the Spawner and tell it to add +1 to the count
        if (BallShooter.Instance != null)
        {
            BallShooter.Instance.RegisterExplosion();
        }
    }

    void Explode()
    {
        // --- NEW: Play the Sound ---
        if (explosionSound != null)
        {
            // PlayClipAtPoint creates a temporary audio source at this position.
            // This is required because the ball is about to be destroyed.
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }
        // ---------------------------

        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject);
    }
}