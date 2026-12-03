using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoBall : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f; // Velocidad de la bola
    public float jumpForce = 5f; // Fuerza de salto
    public float rotationSpeed = 10f; // Suavidad de la rotaci�n
    
    // Dash
    [SerializeField] private float dashSpeed = 6f;
    [SerializeField] private float dashCooldown = 1f;

    private float nextDashTime;
    
    // Max Speed
    [SerializeField] private float maxMoveSpeed = 5f;
    [SerializeField] private float maxDashSpeed = 10f;
    [SerializeField, Min(0.01f)] private float dashSlowdownDuration = 0.6f;

    private float dashUntil = float.NegativeInfinity;
    
    // Speed Boost
    [SerializeField] private Material speedBoostMaterial;

    private Renderer ballRenderer;
    private Material originalMaterial;
    private Coroutine speedBoostRoutine;
    private float speedMultiplier = 1f;
    
    
    private Rigidbody rb;
    private bool isGrounded;

    [Header("Camera Settings")]
    public Transform playerCamera; // C�mara principal
    public Transform cameraPivot; // Objeto vac�o que sirve de pivote
    public float cameraDistance = 5f; // Distancia de la c�mara
    public float cameraHeight = 2f; // Altura de la c�mara
    public float cameraSmoothTime = 0.1f; // Suavidad del seguimiento de la c�mara
    public float mouseSensitivity = 2f; // Sensibilidad del mouse
    private Vector3 cameraVelocity = Vector3.zero;
    private float yaw, pitch;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Vector3 directionToPlayer = transform.position - playerCamera.position;
        yaw = Mathf.Atan2(directionToPlayer.x, directionToPlayer.z) * Mathf.Rad2Deg;
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
        ballRenderer = GetComponent<Renderer>();
        originalMaterial = ballRenderer.sharedMaterial;
        Cursor.lockState = CursorLockMode.Locked; // Bloquea el cursor
    }

    void Update()
    {
        HandleMovement();
        HandleCameraRotation();
    }

    void FixedUpdate()
    {
        SmoothCameraFollow();
        float slowdownProgress = Mathf.Clamp01((Time.time - dashUntil) / dashSlowdownDuration);
        float speedLimit = Mathf.Lerp(maxDashSpeed, maxMoveSpeed, slowdownProgress);
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        if (horizontalVelocity.sqrMagnitude > speedLimit * speedLimit)
        {
            horizontalVelocity = horizontalVelocity.normalized * speedLimit;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
        }
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Direcci�n basada en la c�mara
        Vector3 moveDirection = cameraPivot.forward * moveZ + cameraPivot.right * moveX;
        moveDirection.y = 0f; // Evitar que se incline
        moveDirection.Normalize();
        
        if (Input.GetKeyDown(KeyCode.LeftShift) && moveDirection.sqrMagnitude > 0f && Time.time >= nextDashTime)
        {
            rb.AddForce(moveDirection * dashSpeed, ForceMode.VelocityChange);
            nextDashTime = Time.time + dashCooldown;
            dashUntil = Time.time + 0.5f;
        }

        // Aplicar fuerza al Rigidbody
        rb.AddForce(moveDirection * speed * speedMultiplier, ForceMode.Force);

        // Si hay movimiento, rotar la bola en la direcci�n deseada
        if (moveDirection.magnitude > 0)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);


            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void HandleCameraRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -30f, 60f);

        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    void SmoothCameraFollow()
    {
        Vector3 targetPosition = transform.position - cameraPivot.forward * cameraDistance + Vector3.up * cameraHeight;
        playerCamera.position = Vector3.SmoothDamp(playerCamera.position, targetPosition, ref cameraVelocity, cameraSmoothTime);
        playerCamera.LookAt(transform.position + Vector3.up * 1.5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ShieldBoost"))
        {
            GameManager.Instance.playerHealth.ActivateShield();
            other.enabled = false;
            Destroy(other.gameObject);
            return;
        }
        
        if (!other.CompareTag("SpeedBoost"))
        {
            return;
        }

        other.enabled = false;
        Destroy(other.gameObject);

        if (speedBoostRoutine != null)
        {
            StopCoroutine(speedBoostRoutine);
        }

        speedBoostRoutine = StartCoroutine(ApplySpeedBoost());
    }

    private IEnumerator ApplySpeedBoost()
    {
        speedMultiplier = 2f;
        ballRenderer.sharedMaterial = speedBoostMaterial;

        yield return new WaitForSeconds(10f);

        speedMultiplier = 1f;
        ballRenderer.sharedMaterial = originalMaterial;
        speedBoostRoutine = null;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}