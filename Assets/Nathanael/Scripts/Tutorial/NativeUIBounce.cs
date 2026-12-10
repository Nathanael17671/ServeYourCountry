using System.Collections;
using UnityEngine;

public class NativeUIBounce : MonoBehaviour
{
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private Vector2 startOffset = new Vector2(0f, -800f);
    [SerializeField] private float duration = 0.5f;
    
    // In the Inspector, edit this curve to go from (0,0) -> (0.8, 1.1) -> (1, 1)
    [SerializeField] private AnimationCurve bounceCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.75f, 1.08f),
        new Keyframe(1f, 1f)
    );

    private Vector2 targetPos;

    private void Awake()
    {
        targetPos = panelRect.anchoredPosition;
    }

    private void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(BounceRoutine());
    }

    private IEnumerator BounceRoutine()
    {
        Vector2 startPos = targetPos + startOffset;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Works when game is paused
            float t = Mathf.Clamp01(elapsed / duration);
            float curveValue = bounceCurve.Evaluate(t);

            // LerpUnclamped allows values > 1 for the overshoot bounce
            panelRect.anchoredPosition = Vector2.LerpUnclamped(startPos, targetPos, curveValue);
            yield return null;
        }

        panelRect.anchoredPosition = targetPos;
    }
}
