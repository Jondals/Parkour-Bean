using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Dashing : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform playerCam;
    private Rigidbody rb;
    private PlayerMovement pm;

    [Header("Dashing")]
    public float dashForce;
    public float dashUpwardForce;
    public float maxDashYSpeed;
    public float dashDuration;

    [Header("Camera Effects")]
    public PlayerCam cam;
    public float dashFov;
    public float dashFovDuration = 0.25f;

    [Header("Settings")]
    public bool useCameraForward = true;
    public bool allowAllDirections = true;
    public bool disableGravity = false;
    public bool resetVel = true;

    [Header("Cooldown")]
    public float dashCd;
    private float dashCdTimer;

    [Header("Input")]
    public KeyCode dashKey = KeyCode.E;

    [Header("Ground & Wall Check")]
    public LayerMask groundLayer;
    public LayerMask wallLayer;
    public float checkDistance = 0.1f;
    private bool isGrounded;
    private bool isOnWall;

    [Header("UI")]
    public Image dashUIImage1;
    public Image dashUIImage2;
    public Image dashUIImage3; // Nueva imagen para la tercera carga
    public Sprite dashReadySprite;
    public Sprite dashCooldownSprite;

    [Header("Dash Charges")]
    public int currentDashCharges = 1; // Número inicial de dashes disponibles
    public int maxDashCharges = 1; // Número máximo de dashes disponibles (aumentado a 3)

    [Header("Recharge Settings")]
    public float rechargeDelay = 0.5f; // Tiempo que tarda en recargar el dash al tocar suelo o pared

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();

        UpdateDashUI(); // Actualizar la UI al iniciar el juego
    }

    private void Update()
    {
        CheckGroundedStatus();
        CheckWallStatus();

        if (Input.GetKeyDown(dashKey) && currentDashCharges > 0)
        {
            Dash();
        }

        // Temporizador de cooldown
        if (dashCdTimer > 0)
        {
            dashCdTimer -= Time.deltaTime;
        }
    }

    private void CheckGroundedStatus()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, checkDistance, groundLayer);

        if (isGrounded && currentDashCharges < maxDashCharges)
        {
            StartCoroutine(RechargeDashWithDelay());
        }
    }

    private void CheckWallStatus()
    {
        isOnWall = Physics.Raycast(transform.position, orientation.right, checkDistance, wallLayer) ||
                   Physics.Raycast(transform.position, -orientation.right, checkDistance, wallLayer);

        if (isOnWall && currentDashCharges < maxDashCharges)
        {
            StartCoroutine(RechargeDashWithDelay());
        }
    }

    private void Dash()
    {
        if (dashCdTimer > 0 || currentDashCharges <= 0) return;

        currentDashCharges--; // Disminuye la cantidad de dashes disponibles
        dashCdTimer = dashCd;

        UpdateDashUI(); // Actualiza la UI después de gastar un dash

        pm.dashing = true;
        pm.maxYSpeed = maxDashYSpeed;

        cam.DoFov(dashFov, dashFovDuration);

        Transform forwardT = useCameraForward ? playerCam : orientation;
        Vector3 direction = GetDirection(forwardT);

        Vector3 forceToApply = direction * dashForce + orientation.up * dashUpwardForce;

        if (disableGravity)
            rb.useGravity = false;

        delayedForceToApply = forceToApply;
        Invoke(nameof(DelayedDashForce), 0.025f);

        Invoke(nameof(ResetDash), dashDuration);
    }

    private Vector3 delayedForceToApply;
    private void DelayedDashForce()
    {
        if (resetVel)
            rb.linearVelocity = Vector3.zero;

        rb.AddForce(delayedForceToApply, ForceMode.Impulse);
    }

    private void ResetDash()
    {
        pm.dashing = false;
        pm.maxYSpeed = 0;

        cam.DoFov(85f, dashFovDuration);

        if (disableGravity)
            rb.useGravity = true;
    }

    private Vector3 GetDirection(Transform forwardT)
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 direction = forwardT.forward * verticalInput + forwardT.right * horizontalInput;

        if (verticalInput == 0 && horizontalInput == 0)
        {
            direction = forwardT.forward;
        }

        return direction.normalized;
    }

    // Método para actualizar los sprites de la UI
    public void UpdateDashUI()
    {
        dashUIImage1.sprite = currentDashCharges >= 1 ? dashReadySprite : dashCooldownSprite;
        dashUIImage2.sprite = currentDashCharges >= 2 ? dashReadySprite : dashCooldownSprite;
        dashUIImage3.sprite = currentDashCharges >= 3 ? dashReadySprite : dashCooldownSprite;
    }

    // Corutina para recargar dash con un delay
    private IEnumerator RechargeDashWithDelay()
    {
        yield return new WaitForSeconds(rechargeDelay);

        if (currentDashCharges < maxDashCharges)
        {
            currentDashCharges++;
            UpdateDashUI(); // Actualiza la UI para mostrar que el dash está listo
        }
    }

    // Método para añadir una carga adicional
    public void AddDashCharge()
    {
        if (maxDashCharges < 3)
        {
            maxDashCharges++;
            UpdateDashUI();
        }
    }
}
