using UnityEngine;

public class AmmoCollect : MonoBehaviour
{
    [SerializeField] private int ammoAmount;

    public int GetAmount()
    {
        return ammoAmount;
    }
}
