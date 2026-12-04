using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class CustomerPatienceUI : NetworkBehaviour
{
    [SerializeField] private CustomerController customer;
    [SerializeField] private Camera mainCamera;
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
        canvas.enabled = customer.NetShowPatience.Value;
        patienceFill.fillAmount = customer.NetPatienceNormalized.Value;
        patienceFill.color = Color.Lerp(lowPatienceColor, highPatienceColor, customer.NetPatienceNormalized.Value);
    }


    private void LateUpdate()
    {
        if (canvas == null || mainCamera == null)
        {
            return;
        }

        canvas.transform.rotation = mainCamera.transform.rotation; //canvas.LookAt(mainCamera);
    }
}
