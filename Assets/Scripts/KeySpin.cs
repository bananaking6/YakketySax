using UnityEngine;

public class KeySpin : MonoBehaviour
{
    [SerializeField] private float xSpin;
    [SerializeField] private float ySpin;
    [SerializeField] private float zSpin;

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(xSpin * Time.deltaTime, ySpin * Time.deltaTime, zSpin * Time.deltaTime);
    }
}
