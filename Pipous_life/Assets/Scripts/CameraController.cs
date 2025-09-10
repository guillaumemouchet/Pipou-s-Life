using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    public float smooth = 5.0f;

    [SerializeField]
    private Light starPunctLight;

    // Update is called once per frame
    void Update()
    {
        Vector3 lightPosition = starPunctLight.transform.position;
        Transform cameraTransform = transform;

        Vector3 toStarPunctLight = starPunctLight.transform.position - cameraTransform.position;
        float angle = Vector3.Angle(cameraTransform.forward, toStarPunctLight);
        Vector3 axis = Vector3.Cross(cameraTransform.forward, toStarPunctLight).normalized;
        cameraTransform.Rotate(angle * smooth * Time.deltaTime * axis, Space.World);
    }
}
