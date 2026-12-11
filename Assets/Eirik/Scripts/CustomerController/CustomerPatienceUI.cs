using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class CustomerPatienceUI : NetworkBehaviour
{
    [SerializeField] private CustomerController customer;
    [SerializeField] private UIImageFlash warningIndicator;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image patienceFill;
    [SerializeField] private Color lowPatienceColor = Color.red;
    [SerializeField] private Color highPatienceColor = Color.green;

    private void Update()
    {
        if (customer == null || canvas == null || patienceFill == null)
        {
            return;
        }

        // Read the synced NetworkVariables directly on both Server and Clients
        Quaternion lookRotation = Camera.main.transform.rotation;
        canvas.transform.rotation = lookRotation;
        canvas.enabled = customer.NetShowPatience.Value;
        patienceFill.fillAmount = customer.NetPatienceNormalized.Value;
        patienceFill.color = Color.Lerp(lowPatienceColor, highPatienceColor, customer.NetPatienceNormalized.Value);

        if (warningIndicator != null)
            warningIndicator.inputValue = 1 - customer.NetPatienceNormalized.Value;
    }
}
