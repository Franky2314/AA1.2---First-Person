using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;   

    [Header("Mouse settings")]
    public float mouseSensitivity = 150f;
    public float minVerticalAngle = -80f;   
    public float maxVerticalAngle = 80f;    

    float xRotation = 0f; 
    float yRotation = 0f; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yRotation = transform.rotation.eulerAngles.y;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        
        yRotation += mouseX;

        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minVerticalAngle, maxVerticalAngle);

        transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);         // Player
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);   // Cámara
    }
}