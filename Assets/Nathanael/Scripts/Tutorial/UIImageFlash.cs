using UnityEngine;
using UnityEngine.UI;

public class UIImageFlash : MonoBehaviour
{
    public Color startColor = new Color(1f, 1f, 1f, 0f);
    public Color flashColor = Color.white;

    [Range(0f, 1f)]
    public float inputValue = 0f; // 0.5 = slow, 1 = fast
    public float startFlashPast = 0.5f;
    public float minSpeed = 1f;
    public float maxSpeed = 15f;

    private Image _image;
    private float _timer;

    void Awake()
    {
        _image = GetComponent<Image>();
        _image.color = new Color(1f, 1f, 1f, 0f);
    }

    void Update()
    {
        float normalizedValue = Mathf.InverseLerp(startFlashPast, 1.0f, inputValue);
        if (normalizedValue == 0)
        {
            _image.color = new Color(1f, 1f, 1f, 0f);
            return;
        }
        // Convert the 0-1 slider into an actual flash speed
        float currentSpeed = Mathf.Lerp(minSpeed, maxSpeed, normalizedValue * normalizedValue);

        // Advance timer smoothly so changing speed doesn't cause jitter
        _timer += Time.deltaTime * currentSpeed;

        // Goes back and forth between 0 and 1
        float t = Mathf.PingPong(_timer, 1f);
        _image.color = Color.Lerp(startColor, flashColor, t);
    }
}
