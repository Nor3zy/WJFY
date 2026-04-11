using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Movement : MonoBehaviour
{
    [Header("Основні параметри")]
    public float speed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2.5f;
    public float jumpHeight = 1.2f;
    public float gravity = -9.81f;

    [Header("Огляд мишкою")]
    public float mouseSensitivity = 2f;
    public Camera playerCamera;

    [Header("Присідання / Підкат")]
    public float crouchHeight = 1f;
    public float standHeight = 1.8f;
    public float slideSpeed = 10f;
    public float slideDuration = 0.5f;

    [Header("Візуальна модель")]
    public Transform bodyModel;

    private float cameraStandY = 1.5f;
    private float cameraCrouchY = 0.9f;
    private float cameraSlideY = 0.6f;

    private CharacterController controller;
    private float verticalVelocity = 0f;
    private float verticalRotation = 0f;
    private bool isSliding = false;
    private float slideTimer = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        Cursor.lockState = CursorLockMode.Locked;

        cameraStandY = playerCamera.transform.localPosition.y;
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
        HandleCrouchAndSlide();
        UpdateBodyVisuals();
        UpdateCameraPosition();
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -85f, 85f);
        playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    void HandleMovement()
    {
        if (isSliding) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        bool isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
        bool isSprinting = Input.GetKey(KeyCode.LeftShift) && moveZ > 0 && !isCrouching;

        float currentSpeed = speed;
        if (isSprinting) currentSpeed = sprintSpeed;
        if (isCrouching) currentSpeed = crouchSpeed;

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move.Normalize();

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
                verticalVelocity = -2f;

            if (Input.GetButtonDown("Jump"))
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;
        move *= currentSpeed;
        move += Vector3.up * verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    void HandleCrouchAndSlide()
    {
        bool crouchPressed = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);

        float targetHeight = crouchPressed ? crouchHeight : standHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * 8f);
        controller.center = new Vector3(0, controller.height / 2f, 0);

        if (Input.GetKeyDown(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && controller.isGrounded && !isSliding)
        {
            isSliding = true;
            slideTimer = slideDuration;
        }

        if (isSliding)
        {
            Vector3 slideDir = transform.forward;
            controller.Move(slideDir * slideSpeed * Time.deltaTime);
            slideTimer -= Time.deltaTime;

            if (slideTimer <= 0)
                isSliding = false;
        }
    }
    void UpdateBodyVisuals()
    {
        if (bodyModel == null) return;

        float targetScaleY = Mathf.Lerp(1.8f, 1f, (1.8f - controller.height) / (1.8f - 1f));
        Vector3 targetScale = new Vector3(1f, targetScaleY, 1f);
        bodyModel.localScale = Vector3.Lerp(bodyModel.localScale, targetScale, Time.deltaTime * 10f);

        Vector3 pos = Vector3.zero;
        pos.y = -controller.height * 0.5f + (standHeight * 0.5f);
        bodyModel.localPosition = Vector3.Lerp(bodyModel.localPosition, pos, Time.deltaTime * 10f);

        if (isSliding)
            bodyModel.localRotation = Quaternion.Lerp(bodyModel.localRotation, Quaternion.Euler(45, 0, 0), Time.deltaTime * 8f);
        else
            bodyModel.localRotation = Quaternion.Lerp(bodyModel.localRotation, Quaternion.identity, Time.deltaTime * 8f);
    }

    void UpdateCameraPosition()
    {
        float targetY = cameraStandY;

        if (isSliding)
            targetY = cameraSlideY;
        else if (controller.height < standHeight - 0.3f)
            targetY = cameraCrouchY;

        Vector3 camPos = playerCamera.transform.localPosition;
        camPos.y = Mathf.Lerp(camPos.y, targetY, Time.deltaTime * 8f);
        playerCamera.transform.localPosition = camPos;
    }
}
