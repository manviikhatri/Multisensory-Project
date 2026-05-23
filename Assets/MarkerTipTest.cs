using UnityEngine;

public class RayTest : MonoBehaviour
{
    public Transform tip;
    public float length = 0.1f;

    void Update()
    {
        Vector3 rayOrigin = tip.position + tip.forward * 0.01f; // offset to avoid hitting pen
        Debug.DrawRay(rayOrigin, tip.forward * length, Color.red);

        if (Physics.Raycast(rayOrigin, tip.forward, out RaycastHit hit, length))
        {
            Debug.Log("Hit: " + hit.transform.name);
        }
    }
}