using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class MenuBounceSlide : MonoBehaviour
{
    [Header("Position & Timing")]
    [Tooltip("Offset from the resting position when hidden (e.g., X = -1000 for left, Y = -800 for bottom)")]
    [SerializeField] private Vector2 offscreenOffset = new Vector2(0f, -800f);
    [SerializeField] private float enterDuration = 0.55f;
    [SerializeField] private float exitDuration = 0.35f;
    [SerializeField] private bool startHidden = true;

    [Header("Animation Curves")]
    // Overshoots 1.0 (e.g., to 1.08) and settles back at 1.0 for the bounce
    [SerializeField] private AnimationCurve bounceInCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 2.5f),
        new Keyframe(0.65f, 1.06f, 0f, 0f),
        new Keyframe(1f, 1f, 0f, 0f)
    );

    // Pulls back slightly (< 0) or accelerates smoothly to 1.0
    [SerializeField] private AnimationCurve slideOutCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(1f, 1f, 2.5f, 0f)
    );

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 onScreenPos;
    private Coroutine activeRoutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        onScreenPos = rectTransform.anchoredPosition;

        if (startHidden)
        {
            rectTransform.anchoredPosition = onScreenPos + offscreenOffset;
            SetInteractable(false);
        }
    }    
    
    void OnEnable()
    {
        Open();
    }

    void OnDisable()
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
            activeRoutine = null;
        }
    }

    public void Open()
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        SetInteractable(true);
        activeRoutine = StartCoroutine(AnimateMenu(
            rectTransform.anchoredPosition, 
            onScreenPos, 
            enterDuration, 
            bounceInCurve, 
            disableOnComplete: false
        ));
    }

    public void Close()
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        SetInteractable(false); // Prevent double-clicks while sliding out
        activeRoutine = StartCoroutine(AnimateMenu(
            rectTransform.anchoredPosition, 
            onScreenPos + offscreenOffset, 
            exitDuration, 
            slideOutCurve, 
            disableOnComplete: true
        ));
    }

    private IEnumerator AnimateMenu(Vector2 startPos, Vector2 endPos, float duration, AnimationCurve curve, bool disableOnComplete)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eval = curve.Evaluate(t);

            rectTransform.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, eval);
            yield return null;
        }

        rectTransform.anchoredPosition = endPos;
        activeRoutine = null;

        if (disableOnComplete)
            gameObject.SetActive(false);
    }

    private void SetInteractable(bool state)
    {
        canvasGroup.interactable = state;
        canvasGroup.blocksRaycasts = state;
    }
}