using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
    [System.Serializable]
    public class TimeFrame
    {
        public string Name;
        public Color color;
        public Image image;
        public float time;
    }

    public TimeFrame[] timeFrames;
    public RectTransform clockHand;
    private float totalTime;
    private bool clockRunning;

    void Awake()
    {
        //StartClock();
    }

    void Update()
    {
        if (!clockRunning)
        {
            return;
        }
        SetClockBackGround();
        float rotationSpeed = 360f * Time.deltaTime / totalTime;
        clockHand.Rotate(0f, 0f, -1 * rotationSpeed);
    }

    void SetClockBackGround()
    {
        totalTime = 0;
        foreach(TimeFrame timeFrame in timeFrames)
        {
            totalTime += timeFrame.time;
            timeFrame.image.color = timeFrame.color;
        }
        float currentTimeFrame = totalTime;
        foreach(TimeFrame timeFrame in timeFrames)
        {
            float normalizedTime = Mathf.InverseLerp(0f, totalTime, currentTimeFrame);
            currentTimeFrame -= timeFrame.time;
            timeFrame.image.fillAmount = normalizedTime;
        }
    }

    public void StartClock()
    {
        SetClockBackGround();
        StartCoroutine(ClockTimer());
    } 

    IEnumerator ClockTimer()
    {
        clockRunning = true;
        yield return new WaitForSeconds(totalTime);
        clockRunning = false;
    }
}
