using UnityEngine;

[RequireComponent(typeof(Camera))]
public class URPVerticalFlip : MonoBehaviour
{
    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    // Called every frame before rendering begins
    void OnPreCull()
    {
        // Flip the projection matrix vertically
        cam.projectionMatrix = cam.projectionMatrix * Matrix4x4.Scale(new Vector3(1, -1, 1));
        GL.invertCulling = true;
    }

    void OnPostRender()
    {
        GL.invertCulling = false;
    }
}
