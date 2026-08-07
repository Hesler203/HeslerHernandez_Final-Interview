using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private InputActionReference cameraMoveActionRef;
    [SerializeField] private float moveDeadzone = 0.001f;
    [SerializeField] private float moveSpeed;
    private Vector2 cameraMoveInput;

    void OnEnable()
    {
        cameraMoveActionRef.action.Enable();
    }

    void OnDisable()
    {
        cameraMoveActionRef.action.Disable();
    }

    void Update()
    {
        cameraMoveInput = cameraMoveActionRef.action.ReadValue<Vector2>();

        HandleCameraMovement();
    }

    private void HandleCameraMovement()
    {
        if (Mathf.Abs(cameraMoveInput.sqrMagnitude) > moveDeadzone)
        {
            Vector3 moveDirection = new Vector3(cameraMoveInput.x, 0, cameraMoveInput.y).normalized;

            transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
        }
    }

    private void HandleCameraZoom()
    {
        //Camera.main
    }
}
