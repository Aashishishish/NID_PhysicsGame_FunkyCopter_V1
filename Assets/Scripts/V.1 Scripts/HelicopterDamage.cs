using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HelicopterDamage : MonoBehaviour
{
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

    [Header("Camera Shake")]
    public CameraFollow cameraScript;

    //SHAKE SETTINGS
    [Tooltip("Shake intensity for normal balls")]
    public float normalShakeDuration = 0.4f;
    public float normalShakePower = 0.5f;

    [Tooltip("Shake intensity for BOSS collision")]
    public float bossShakeDuration = 0.8f;
    public float bossShakePower = 1.5f;
    // -----------------------------

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip crashSound;

    [Header("Settings")]
    public float restartDelay = 3.0f;

    private int hitCount = 0;
    private bool isDead = false;

    void Start()
    {
        if (sfxSource == null) sfxSource = GetComponent<AudioSource>();

        if (cameraScript == null && Camera.main != null)
        {
            cameraScript = Camera.main.GetComponent<CameraFollow>();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        //check tags
        bool isBoss = collision.gameObject.CompareTag("Boss");
        bool isBall = collision.gameObject.CompareTag("Ball");

        if (!isBall && !isBoss) return;

        // Play Sound
        if (sfxSource != null && crashSound != null)
        {
            sfxSource.PlayOneShot(crashSound);
        }

        //TRIGGER CAMERA SHAKE
        if (cameraScript != null)
        {
            if (isBoss)
            {
                // Trigger the VIOLENT shake settings
                cameraScript.TriggerShake(bossShakeDuration, bossShakePower);
            }
            else
            {
                // Trigger the NORMAL shake settings
                cameraScript.TriggerShake(normalShakeDuration, normalShakePower);
            }
        }
        // --------------------------------------------

        hitCount++;

        // Handle Damage Visuals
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

    // Spawn and attach VFX to the specified target part
    void SpawnAndAttachVFX(GameObject vfxPrefab, GameObject attachTarget)
    {
        if (vfxPrefab != null && attachTarget != null)
        {
            GameObject vfx = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
            vfx.transform.SetParent(attachTarget.transform);
        }
    }

    // Detach the specified part from the helicopter and apply physics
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

        if (RestartGame.instance != null)
        {
            RestartGame.instance.TriggerGameOver();
        }
        else
        {
            Debug.LogWarning("RestartGame instance not found. Reloading scene...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}