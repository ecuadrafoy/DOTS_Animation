
using Unity.Cinemachine;
using UnityEngine;

public class PlayerControllerAdv : MonoBehaviour
{
    public float currentSpeed { get; private set; }
    private CharacterController controller;
    [SerializeField] CinemachineCamera virtualCamera;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] private float gravity = 0;
    [SerializeField] float jumpHeight = 2f;

    private float verticalVelocity;

    private float xRotation;
    [SerializeField] float mouseSensitivity;
    private float moveInput;
    private float turnInput;
    private float mouseX;
    private float mouseY;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        InputManager();
        Movement();
    }

    private void Movement()
    {
        GroundMovement();
        Turn();
    }

    private void GroundMovement()
    {
        Vector3 move = new Vector3(turnInput, 0, moveInput);
        move = virtualCamera.transform.TransformDirection(move);
        move.y = VerticalForceCalcualtion();
        move *= moveSpeed;
        controller.Move(move * Time.deltaTime);

        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        currentSpeed = horizontalVelocity.magnitude;
    }

    private void Turn()
    {
        mouseX *= mouseSensitivity * Time.deltaTime;
        mouseY *= mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        virtualCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
    private float VerticalForceCalcualtion()
    {
        if (controller.isGrounded)
        {
            verticalVelocity -= 1f;
            if (Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
            }

        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }
        return verticalVelocity;
    }


    private void InputManager()
    {
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");
    }
}
