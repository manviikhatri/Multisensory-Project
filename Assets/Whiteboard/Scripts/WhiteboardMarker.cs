using System.Linq;
using UnityEngine;

public class WhiteboardMarker : MonoBehaviour
{
    public Transform tip;        // assign the tip child here
    public int penSize = 8;
    private Color[] colors;
    private Whiteboard whiteboard;
    private Vector2 lastUV;
    private bool drawingLastFrame;

    void Start()
    {
        colors = Enumerable.Repeat(Color.black, penSize * penSize).ToArray();
    }

    void Update()
    {
        RaycastHit hit;
        Vector3 rayOrigin = tip.position + tip.forward * 0.01f;

        if (Physics.Raycast(rayOrigin, tip.forward, out hit, 0.1f))
        {
            if (hit.transform.CompareTag("Whiteboard"))
            {
                if (whiteboard == null)
                    whiteboard = hit.transform.GetComponent<Whiteboard>();

                Vector2 uv = hit.textureCoord;
                int x = Mathf.Clamp((int)(uv.x * whiteboard.textureSize.x - penSize / 2), 0, (int)whiteboard.textureSize.x - penSize);
                int y = Mathf.Clamp((int)(uv.y * whiteboard.textureSize.y - penSize / 2), 0, (int)whiteboard.textureSize.y - penSize);

                if (drawingLastFrame)
                {
                    for (float t = 0; t <= 1; t += 0.01f)
                    {
                        int lerpX = (int)Mathf.Lerp(lastUV.x, x, t);
                        int lerpY = (int)Mathf.Lerp(lastUV.y, y, t);
                        whiteboard.texture.SetPixels(lerpX, lerpY, penSize, penSize, colors);
                    }
                }

                whiteboard.texture.Apply();
                lastUV = new Vector2(x, y);
                drawingLastFrame = true;
                return;
            }
        }

        drawingLastFrame = false;
        whiteboard = null;
    }
}