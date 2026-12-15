using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UITextMoveFade : MonoBehaviour
{
    [Header("Change Display")]
    [SerializeField] private GameObject textChangeObject;
    [SerializeField] private Color positiveValue = Color.green;
    [SerializeField] private Color negativeValue = Color.red;
    [SerializeField] private float moveSpeed = 2;
    [SerializeField] private float duration = 1;
    [SerializeField] private float exponent = 3;
    [SerializeField] private bool fadeIn = false;
    [SerializeField] private float value = 10;

    void Awake()
    {
        textChangeObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            UpdateCurrencyDisplay(value);
        }
    }

    internal void UpdateCurrencyDisplay(float changeAmount)
    {
        DisplayChangeAmount(changeAmount, textChangeObject.transform.parent, true);
    }

    void DisplayChangeAmount(float changeAmount, Transform parentLocation, bool shouldMove)
    {
        GameObject currentChangeDisplay = Instantiate(textChangeObject, textChangeObject.transform.position, Quaternion.identity, parentLocation);
        currentChangeDisplay.SetActive(true);
        TextMeshProUGUI changeText = currentChangeDisplay.GetComponent<TextMeshProUGUI>();
        

        if (changeAmount > 0) // Positive Number
        {
            changeText.text = "+" + changeAmount.ToString("0");
            changeText.color = positiveValue;
        }
        else if (changeAmount < 0)// Negative Number
        {
            changeText.text = changeAmount.ToString("0");
            changeText.color = negativeValue;
        }
        else // Number 0
        {
            changeText.text = "-";
            changeText.color = Color.black;
        }

        Rigidbody2D currencyChangeRb = currentChangeDisplay.GetComponent<Rigidbody2D>();
        if (currencyChangeRb != null && shouldMove)
        {
            currencyChangeRb.linearVelocity = Vector2.up * moveSpeed;    
        }

        StartCoroutine(TextFade(currentChangeDisplay, changeText));
    }

    IEnumerator TextFade(GameObject currentChangeDisplay, TextMeshProUGUI myText)
    {
        float timeElapsed = 0f;
        Color textColor = myText.color;
        Color imageColor = Color.white;
        Image changeLogo = currentChangeDisplay.GetComponentInChildren<Image>();
        if (changeLogo != null)
            imageColor = changeLogo.color;

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;

            // Calculate normalized time
            float t = timeElapsed / duration;

            // Apply the exponential curve to the progress fraction
            float exponentialT = Mathf.Pow(t, exponent);

            // Interpolate between start and end values
            if (fadeIn)
            {
                float alphaValue = Mathf.Lerp(0, 1, exponentialT);
                textColor.a = alphaValue;
                imageColor.a = alphaValue;
            }
            else
            {
                float alphaValue = Mathf.Lerp(1, 0, exponentialT);
                textColor.a = alphaValue;
                imageColor.a = alphaValue;
            }
            
            myText.color = textColor;
            if (changeLogo != null)
                changeLogo.color = imageColor;

            yield return null;
        }

        // Ensure it strictly ends exactly at the destination value
        if (fadeIn)
        {
            textColor.a = 1;
            imageColor.a = 1;
            myText.color = textColor;
            if (changeLogo != null)
                changeLogo.color = imageColor;
        }
        else
            Destroy(currentChangeDisplay, 0.1f);

    }
}
