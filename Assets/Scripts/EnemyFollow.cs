using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float range;
    private Transform target;
    private Rigidbody rigi;
    private RaycastHit hit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigi = GetComponent<Rigidbody>();
        target = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(this.transform.position, target.position - this.transform.position, out hit, range))
        {
            if (hit.transform.CompareTag("Player"))
            {
                Vector3 direction = target.position - this.transform.position;
                Vector3 velo = direction.normalized * speed * Time.deltaTime;
                rigi.MovePosition(rigi.position + velo);
            }
        }
    }
}
