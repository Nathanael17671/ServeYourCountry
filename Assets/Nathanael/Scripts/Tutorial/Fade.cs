using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{
    [SerializeField] private Image imageRenderer;
    [SerializeField] private float fadeStartDelay = 0f; 
    [SerializeField] private float fadeDuration = 2f; 
    [SerializeField] private Color startColor = new Color(1, 1, 1, 1);
    [SerializeField] private Color endColor = new Color(1, 1, 1, 0);

    void Start()
    {
        imageRenderer.gameObject.SetActive(true);
        FadeColor(startColor, endColor, fadeDuration, fadeStartDelay);
    }

    public void FadeColor(Color fromColor, Color toColor, float duration, float startDelay)
    {
        imageRenderer.gameObject.SetActive(true);
        StartCoroutine(FadeColorCoroutine(fromColor, toColor, duration, startDelay));
    }

    IEnumerator FadeColorCoroutine(Color fromColor, Color toColor, float duration, float startDelay)
    {
        yield return new WaitForSeconds(startDelay);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            
            imageRenderer.color = Color.Lerp(fromColor, toColor, t);
            
            yield return null;
        }

        imageRenderer.color = toColor;
        if (toColor.a == 0)
        {
            imageRenderer.gameObject.SetActive(false);
        }
    }
}