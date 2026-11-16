using UnityEngine;

public class CanManager : MonoBehaviour
{
    public Rigidbody[] cans;

    void Start()
    {
        foreach (var rb in cans)
            rb.isKinematic = true;
    }

    public void EnablePhysics()
    {
        foreach (var rb in cans)
            rb.isKinematic = false;
    }
}