using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HelicopterDamage : MonoBehaviour
{
    [Header("Helicopter Parts")]
    public GameObject tailSection;
    public GameObject fuselageSection;
    public GameObject mainBodySection;

    [Header("Audio")] // --- NEW SECTION ---
    public AudioSource sfxSource;   // The speaker on the helicopter
    public AudioClip crashSound;    // The sound file (Bang!)

    [Header("Settings")]
    public float restartDelay = 3.0f;

    private int hitCount = 0;
    private bool isDead = false;

    void Start()
    {
        // Automatically find the Audio Source on this object
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Ball")) return;

        // --- NEW: Play Sound ---
        if (sfxSource != null && crashSound != null)
        {
            // PlayOneShot allows sounds to overlap (so 2 hits = 2 sounds)
            sfxSource.PlayOneShot(crashSound);
        }
        // -----------------------

        hitCount++;

        if (hitCount == 1)
        {
            DetachPart(tailSection);
        }
        else if (hitCount == 2)
        {
            DetachPart(fuselageSection);
        }
        else if (hitCount >= 3)
        {
            DetachPart(mainBodySection);
            StartCoroutine(GameOverSequence());
        }
    }

    // ... (Keep the rest of your DetachPart and GameOverSequence code exactly the same) ...
    // Below is just the DetachPart function for reference if you need to copy-paste the whole file
    void DetachPart(GameObject part)
    {
        if (part == null) return;

        part.transform.parent = null;
        Rigidbody rb = part.AddComponent<Rigidbody>();
        rb.mass = 50f;

        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null) 
        {
            Collider[] mainColliders = GetComponentsInChildren<Collider>();
            foreach (Collider mainCol in mainColliders)
            {
                if (mainCol != partCollider) Physics.IgnoreCollision(partCollider, mainCol);
            }
        }

        Vector3 randomForce = Random.insideUnitSphere * 10f;
        rb.AddForce(randomForce, ForceMode.Impulse);
        rb.AddTorque(randomForce, ForceMode.Impulse);
    }

    IEnumerator GameOverSequence()
    {
        isDead = true;
        Debug.Log("GAME OVER");
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}