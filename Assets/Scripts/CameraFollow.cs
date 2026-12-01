using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform toFollow;
    [SerializeField] private float zOff;
    [SerializeField] private float yOff;
    [SerializeField] private float slew;

    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition = toFollow.position - toFollow.forward * zOff;
        newPosition.y += yOff;
        this.transform.position = newPosition;

        Quaternion newRotation = Quaternion.LookRotation(toFollow.position - this.transform.position);
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, newRotation, slew);
    }
}
