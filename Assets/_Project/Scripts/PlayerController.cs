using UnityEngine;
using UnityEngine.InputSystem;

/// Movement: WASD to walk, hold Shift to run, mouse to look around.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;   // the Main Camera (child of Player)
    [SerializeField] private float walkSpeed = 1.8f;      // metres per second
    [SerializeField] private float runSpeed = 4.5f;       // while Shift is held
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private float pitch;              // up/down angle of the camera in degrees
    private float verticalVelocity;   // falling speed

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;   // hide the mouse and keep it in the window
    }

    private void Update()
    {
        // --- LOOK ---
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(Vector3.up, mouseDelta.x);             // turn the body left/right (yaw)
        pitch = Mathf.Clamp(pitch - mouseDelta.y, -80f, 80f);   // limit up/down so we can't flip over
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // --- MOVE ---
        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;

        // Convert input from local space (player's right/forward) into world space
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        float speed = Keyboard.current.leftShiftKey.isPressed ? runSpeed : walkSpeed;
        move = Vector3.ClampMagnitude(move, 1f) * speed;

        // --- GRAVITY ---
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);   // deltaTime makes speed independent of FPS

        // --- ESC frees the mouse ---
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
    }
}