using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(PlayerInput))]

public class CameraThirdPerson : MonoBehaviour
{
    private const float YMin = -50.0f;
    private const float YMax = 50.0f;

    [Header("Target")]
    public Transform lookAt;
    public Transform player;

    [Header("Camera Settings")]
    public float distance = 10.0f;
    public float sensitivity = 100.0f; 

    private float currentX = 0.0f;
    private float currentY = 0.0f;
    private Vector2 lookInput;

    private PlayerInput playerInput;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    void OnEnable()
    {
        playerInput.actions["Look"].performed += OnLookPerformed;
        playerInput.actions["Look"].canceled += OnLookCanceled;
    }

    void OnDisable()
    {
        playerInput.actions["Look"].performed -= OnLookPerformed;
        playerInput.actions["Look"].canceled -= OnLookCanceled;
    }

    void OnLookPerformed(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    void OnLookCanceled(InputAction.CallbackContext context)
    {
        lookInput = Vector2.zero;
    }

    void LateUpdate()
    {
        currentX += lookInput.x * sensitivity * Time.deltaTime;
        currentY -= lookInput.y * sensitivity * Time.deltaTime; 

        currentY = Mathf.Clamp(currentY, YMin, YMax);

        Vector3 direction = new Vector3(0, 0, -distance);
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        transform.position = lookAt.position + rotation * direction;
        transform.LookAt(lookAt.position);
    }
}
