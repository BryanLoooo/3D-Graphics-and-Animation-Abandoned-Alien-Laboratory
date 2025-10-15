// Import libraries and modules
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// thirdPersonCamera class
public class ThirdPersonCamera : MonoBehaviour
{
    // Variable declaration and intialization
    [Header("Target Settings")]
    public Transform target;

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0, 5, -10);
    public float smoothSpeed = 0.125f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 200f;
    public float mouseSensitivity = 1.5f;

    // Horizontal rotation angle
    private float currentYaw = 0f;

    // Vertical rotation angle
    private float currentPitch = 0f;

    // Minimum pitch angle
    public float minPitch = -30f;

    // Maximum pitch angle
    public float maxPitch = 60f;

    
    // LateUpdate function, verifies that the target object has not been set
    private void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Target not assigned for ThirdPersonCamera script.");
            return;
        }

        // HandleRotation function to handle camera rotation
        HandleRotation();

        // ensure that the camera follows the target smoothly
        Vector3 desiredPosition = target.position + Quaternion.Euler(currentPitch, currentYaw, 0) * offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Ensures that the camera looks at the target
        transform.LookAt(target.position + Vector3.up * offset.y / 2);
    }

    // HandleRotation function
    private void HandleRotation()
    {
        // Recieves the mouse position to allow the camera to view at different directions
        float horizontalInput = Input.GetAxis("Mouse X") * mouseSensitivity;
        float verticalInput = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Update yaw and pitch based on input
        currentYaw += horizontalInput * rotationSpeed * Time.deltaTime;
        currentPitch -= verticalInput * rotationSpeed * Time.deltaTime;

        // Clamp the pitch to avoid flipping
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
    }
}
