using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HelicopterDamage : MonoBehaviour
{
    // --- OLD MANAGER VARIABLE REMOVED FROM HERE --- 

    [Header("Helicopter Parts")]
    public GameObject tailSection;
    public GameObject fuselageSection;
    public GameObject mainBodySection;

    [Header("Visual Effects")]
    public GameObject tailExplosionVFX;      
    public GameObject fuselageExplosionVFX;  
    public GameObject fatalExplosionVFX;     

    [Header("Persistent Body Damage")] 
    public GameObject firstHitBodyVFX;       
    public GameObject secondHitBodyVFX;      

    [Header("Audio")]
    public AudioSource sfxSource;   
    public AudioClip crashSound;    

    [Header("Settings")]
    public float restartDelay = 3.0f;

    private int hitCount = 0;
    private bool isDead = false;

    void Start()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

        // --- OLD FIND CODE REMOVED ---
        // We don't need to look for anything here anymore.
        // The RestartGame singleton is global, so we just call it when we need it.
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        if (!collision.gameObject.CompareTag("Ball") && !collision.gameObject.CompareTag("Boss"))
        {
            return;
        }

        if (sfxSource != null && crashSound != null)
        {
            sfxSource.PlayOneShot(crashSound);
        }

        hitCount++;

        if (hitCount == 1)
        {
            SpawnAndAttachVFX(tailExplosionVFX, tailSection);
            DetachPart(tailSection);
            SpawnAndAttachVFX(firstHitBodyVFX, mainBodySection);
        }
        else if (hitCount == 2)
        {
            SpawnAndAttachVFX(fuselageExplosionVFX, fuselageSection);
            DetachPart(fuselageSection);
            SpawnAndAttachVFX(secondHitBodyVFX, mainBodySection);
        }
        else if (hitCount >= 3)
        {
            if (fatalExplosionVFX != null)
            {
                Instantiate(fatalExplosionVFX, transform.position, Quaternion.identity);
            }

            DetachPart(mainBodySection);
            StartCoroutine(GameOverSequence());
        }
    }

    void SpawnAndAttachVFX(GameObject vfxPrefab, GameObject attachTarget)
    {
        if (vfxPrefab != null && attachTarget != null)
        {
            GameObject vfx = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
            vfx.transform.SetParent(attachTarget.transform);
        }
    }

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

        // --- NEW LOGIC ---
        // We talk directly to the global RestartGame script
        if (RestartGame.instance != null)
        {
            RestartGame.instance.TriggerGameOver();
        }
        else
        {
            // Fallback: Just restart if the Manager is missing
            Debug.LogWarning("RestartGame instance not found. Reloading scene...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}