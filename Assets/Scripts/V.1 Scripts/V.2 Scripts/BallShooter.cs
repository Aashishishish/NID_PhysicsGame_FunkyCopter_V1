using UnityEngine;

public class BallShooter : MonoBehaviour
{
    public static BallShooter Instance; 

    private GameObject dangerBallPrefab;
    private GameObject bossPrefab; 

    // (Audio slots removed from here)

    public float timeBetweenSpawns = 10f;
    private float timer = 0f;
    private int explosionCount = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        dangerBallPrefab = Resources.Load<GameObject>("Prefabs/DangerBall");
        bossPrefab = Resources.Load<GameObject>("Prefabs/BossDangerBall");

        if (dangerBallPrefab == null || bossPrefab == null)
        {
            Debug.LogError("Error: Could not find Prefabs in Resources/Prefabs folder.");
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= timeBetweenSpawns)
        {
            SpawnBall();
            timer = 0f; 
        }
    }

    void SpawnBall()
    {
        if (dangerBallPrefab != null)
        {
            Instantiate(dangerBallPrefab, transform.position, Quaternion.identity);
        }
    }

    public void RegisterExplosion()
    {
        explosionCount++;
        
        if (explosionCount >= 5)
        {
            // Optional: Keep the small delay we discussed to prevent glitches
            Invoke("SpawnBoss", 0.1f); 
            explosionCount = 0; 
        }
    }

    void SpawnBoss()
    {
        if (bossPrefab != null)
        {
            Debug.Log("BOSS SPAWNED!");
            // (Sound playing logic removed from here)
            Instantiate(bossPrefab, transform.position, Quaternion.identity);
        }
    }
}