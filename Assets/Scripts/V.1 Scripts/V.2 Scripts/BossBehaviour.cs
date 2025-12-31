using UnityEngine;

public class BossBehavior : MonoBehaviour
{
    public GameObject bossExplosionVFX;

    void Start()
    {
        // Start the 10-second countdown
        Invoke("Explode", 7.4f);
    }

    void Explode()
    {
        if (bossExplosionVFX != null)
        {
            Instantiate(bossExplosionVFX, transform.position, Quaternion.identity);
        }
        
        // This destroys the Boss object (and the attached audio sources stop)
        Destroy(gameObject);
    }
}