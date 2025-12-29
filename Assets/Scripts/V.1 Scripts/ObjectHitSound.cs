using UnityEngine;

public class ObjectHitSound : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip hitSound;

    [Range(0.8f, 1.2f)]
    public float minPitch = 0.9f; // Low tone limit
    [Range(0.8f, 1.2f)]
    public float maxPitch = 1.1f; // High tone limit

    private void OnCollisionEnter(Collision collision)
    {
        // Only make sound if hit by the Ball
        if (collision.gameObject.CompareTag("Ball"))
        {
            if (audioSource != null && hitSound != null)
            {
                // 1. Randomize the pitch slightly for variety
                audioSource.pitch = Random.Range(minPitch, maxPitch);
                
                // 2. Play the sound (OneShot allows overlapping sounds)
                audioSource.PlayOneShot(hitSound);
            }
        }
    }

    void Start()
    {
        // Auto-find the speaker if you forgot to drag it
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }
}