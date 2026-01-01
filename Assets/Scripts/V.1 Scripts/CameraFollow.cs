using UnityEngine;

//Camera follow script and Camera Shake
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 

    [Header("Settings")]
    public float smoothTime = 0.25f; 
    public Vector3 offset; 

    [Header("Boundary Limits")]
    public float minHeight = 2f;    
    public float maxHeight = 20f;   
    public float minZ = -15f;       
    public float maxZ = 15f;        

    [Header("Screen Shake")]
   
    public float shakeFrequency = 20f; 
    
    private Vector3 currentVelocity;
    private Vector3 logicalPosition; 

    private float currentShakeDuration = 0f;
    //We need to remember the starting total time to calculate percentage
    private float totalShakeDuration = 0f; 
    private float currentShakePower = 0f;

    private float constantShakePower = 0f;

    private float noiseSeed;

    void Start()
    {
        if (target != null)
        {
            offset = transform.position - target.position;
        }

        logicalPosition = transform.position;
        noiseSeed = Random.Range(0f, 100f);
    }

    public void TriggerShake(float duration, float magnitude)
    {
        currentShakeDuration = duration;
        // SAVE THE TOTAL DURATION
        totalShakeDuration = duration; 
        currentShakePower = magnitude;
        noiseSeed += 1.0f; 
    }

    public void StartConstantShake(float magnitude)
    {
        constantShakePower = magnitude;
    }

    public void StopConstantShake()
    {
        constantShakePower = 0f;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Logical Position (Smooth Follow)
        Vector3 targetPosition = target.position + offset;
        targetPosition.x = transform.position.x; 
        targetPosition.y = Mathf.Clamp(targetPosition.y, minHeight, maxHeight);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);

        logicalPosition = Vector3.SmoothDamp(logicalPosition, targetPosition, ref currentVelocity, smoothTime);

        // Calculate Combined Shake Power
        float activePower = constantShakePower;

        if (currentShakeDuration > 0 && totalShakeDuration > 0)
        {
            // THE SMOOTHING Of Shake Over Time
            // Calculate percentage of time remaining (1.0 down to 0.0)
            float fadeFactor = currentShakeDuration / totalShakeDuration;

            // Apply fade factor to the blast power
            float fadedBlastPower = currentShakePower * fadeFactor;

            // Compare the faded blast vs the constant rumble
            activePower = Mathf.Max(constantShakePower, fadedBlastPower);

            // Count down real time
            currentShakeDuration -= Time.deltaTime;
        }

        // Apply Noise
        Vector3 shakeOffset = Vector3.zero;
        
        if (activePower > 0)
        {
            float time = Time.time * shakeFrequency;
            float x = (Mathf.PerlinNoise(noiseSeed, time) - 0.5f) * 2.2f;
            float y = (Mathf.PerlinNoise(time, noiseSeed) - 0.5f) * 2.2f;
            
            shakeOffset = new Vector3(x, y, 0) * activePower;
        }

        transform.position = logicalPosition + shakeOffset;
    }
}