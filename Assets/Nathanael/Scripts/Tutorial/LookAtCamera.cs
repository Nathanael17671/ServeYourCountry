using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    void Update()
    {
        Quaternion lookRotation = Camera.main.transform.rotation;
        transform.rotation = lookRotation;
    }
}