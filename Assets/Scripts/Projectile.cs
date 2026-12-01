using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifespan;
    private Rigidbody rigi;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigi = GetComponent<Rigidbody>();
        rigi.AddForce(this.transform.forward * speed, ForceMode.Impulse);
        Destroy(gameObject, lifespan);    
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.transform.tag == "Enemy")
        {
            Destroy(other.gameObject);
        }
        Destroy(gameObject);
    }
}
