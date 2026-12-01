using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyFollower : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform playerTarget;
    public float moveSpeed = 8f;
    public float kickForce = 30f;

    [Header("Fall & Removal Settings")]
    public float fallAngleThreshold = 60f; // Tipped past 60 degrees means they fell over
    public float removalDuration = 0.5f;   // How long the shrink animation lasts
    
    private Rigidbody rb;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // 1. Completely unlock physics rotation ("break their ankles")
        rb.constraints = RigidbodyConstraints.None;

        // 2. Initial random explosion kick
        Vector3 randomDirection = Random.insideUnitSphere.normalized;
        rb.AddForce(randomDirection * kickForce, ForceMode.Impulse);

        // Auto-find player if not assigned in Inspector
        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTarget = player.transform;
        }
    }

    void FixedUpdate()
    {
        if (isDead || playerTarget == null) return;

        // Optimized Physics Follow Logic
        MoveTowardsPlayer();
    }

    void Update()
    {
        if (isDead) return;

        // Check if enemy fell over
        CheckIfFallen();
    }

    private void MoveTowardsPlayer()
    {
        // Get direction to player on the XZ plane (ignoring height differences to prevent floating)
        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0f; 

        // Use sqrMagnitude to avoid heavy square-root math operations
        if (direction.sqrMagnitude > 0.1f)
        {
            direction.Normalize();
            
            // Maintain current vertical velocity (gravity) but apply forward movement speed
            Vector3 currentVelocity = rb.linearVelocity; // Use rb.velocity in Unity 2022 or older
            rb.linearVelocity = new Vector3(direction.x * moveSpeed, currentVelocity.y, direction.z * moveSpeed);
        }
    }

    private void CheckIfFallen()
    {
        // Measures angle deviation between the enemy's local up vector and world up vector
        float angle = Vector3.Angle(transform.up, Vector3.up);

        if (angle > fallAngleThreshold)
        {
            TriggerFallRemoval();
        }
    }

    private void TriggerFallRemoval()
    {
        isDead = true;
        
        // Freeze physics completely during the removal animation
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        // Start code-driven removal animation (Zero GC allocations, fast execution)
        StartCoroutine(RemovalAnimationCoroutine());
    }

    private IEnumerator RemovalAnimationCoroutine()
    {
        Vector3 initialScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < removalDuration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / removalDuration;

            // Smoothly shrink the enemy to nothing
            transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, percent);
            
            yield return null; 
        }

        // Clean removal from memory
        Destroy(gameObject);
    }
}
