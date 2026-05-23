using UnityEngine;

public class ScaleOnEnter : MonoBehaviour
{
    // Factor to scale by (2 = double size)
    public float scaleFactor = 2f;

    // Maximum number of times to scale
    private int maxScales = 2;
    private int currentScales = 0;

    // Tag to check for collision
    public string targetTag = "Cube";

    private void OnCollisionEnter(Collision collision)
    {
        // Scale the object when colliding with the specified tag, up to maxScales times
        if (collision.gameObject.CompareTag(targetTag) && currentScales < maxScales)
        {
            transform.localScale *= scaleFactor;
            currentScales++;
        }
    }
}