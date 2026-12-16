using UnityEngine;

[RequireComponent(typeof(Camera))]
public class LockAspectRatio : MonoBehaviour
{
    public Vector2 targetAspect = new Vector2(16f, 9f);

    private Camera cam;
    private int lastWidth;
    private int lastHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateViewport();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            UpdateViewport();
        }
    }

    void UpdateViewport()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / (targetAspect.x / targetAspect.y);

        if (scaleHeight < 1f)
        {
            // Letterbox (top & bottom bars)
            cam.rect = new Rect(0f, (1f - scaleHeight) / 2f, 1f, scaleHeight);
        }
        else
        {
            // Pillarbox (left & right bars)
            float scaleWidth = 1f / scaleHeight;
            cam.rect = new Rect((1f - scaleWidth) / 2f, 0f, scaleWidth, 1f);
        }
    }
}
