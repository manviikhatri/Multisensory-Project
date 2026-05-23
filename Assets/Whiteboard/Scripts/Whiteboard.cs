using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(MeshCollider))]
public class Whiteboard : MonoBehaviour
{
    public Texture2D texture;
    public Vector2 textureSize = new Vector2(2048, 2048);

    void Start()
    {
        texture = new Texture2D((int)textureSize.x, (int)textureSize.y);
        // Fill with white so drawings are visible
        Color[] fillColor = Enumerable.Repeat(Color.white, (int)(textureSize.x * textureSize.y)).ToArray();
        texture.SetPixels(fillColor);
        texture.Apply();

        var r = GetComponent<Renderer>();
        r.material = new Material(r.material); // instance material
        r.material.mainTexture = texture;
    }
}