using UnityEngine;

public class CapsuleColliderHandler : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Capsule hit: " + collision.gameObject.name + " on layer: " + collision.gameObject.layer);

        // Cache the Ground layer ID safely
        int groundLayer = LayerMask.NameToLayer("Ground");

        // Check if the hit object matches the Ground layer
        if (collision.gameObject.layer == groundLayer)
        {
            // Try to find the EnemyFollow script on parent/root
            EnemyFollow enemy = GetComponentInParent<EnemyFollow>();
            
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
            else
            {
                // Fallback: instantly destroy the entire enemy root hierarchy
                Destroy(transform.root.gameObject);
            }
        }
    }
}