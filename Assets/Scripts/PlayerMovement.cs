using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed;
    public float slideSpeed;
    public float wallrunSpeed;
    public float swingSpeed;
    public float maxYSpeed;
    public float speedIncreaseMultiplier;
    public float slopeIncreaseMultiplier;
    public float groundDrag;

    private float moveSpeed;
    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;
    private MovementState lastState;
    private bool keepMomentum;

    [Header("Grappling")]
    public float dashSpeed;
    public float dashSpeedChangeFactor;

    [Header("Jumping")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public LayerMask whatIsPlatform;  // Añadir una capa para las plataformas
    bool grounded;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitingSlope;

    [Header("UI Elements")]
    public TextMeshProUGUI speedText;  // Referencia al texto de TextMeshPro para mostrar la velocidad
    private float highestSpeedRecorded; 

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    [Header("Camera Effects")]
    public PlayerCam cam;
    public float grappleFov = 95f; 

    Vector3 moveDirection;

    Rigidbody rb;

    private Transform platform;
    private Vector3 platformOffset;

    public MovementState state;
    public enum MovementState
    {
        idle,
        freeze,
        walking,
        swinging,
        wallrunning,
        dashing,
        sliding,
        air
    }

    public bool sliding;
    public bool swinging;
    public bool freeze;
    public bool activeGrapple;
    public bool dashing;
    public bool wallrunning;
    public bool idle;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        
        readyToJump = true;

        highestSpeedRecorded = 0f;
    }

    private void Update()
    {
        // ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        // Check for platform ground
        bool onPlatform = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsPlatform);
        if (onPlatform && !grounded)
        {
            grounded = true;
        }

        if(freeze)
        {
            rb.linearVelocity = Vector3.zero;
        }

        UpdateSpeedText();
        MyInput();
        SpeedControl();
        StateHandler();

        // handle drag
        if (grounded && !activeGrapple)
        {
            if (state == MovementState.idle || state == MovementState.walking)
            {
                rb.linearDamping = groundDrag;
            }
            else
            {
                rb.linearDamping = 0;
            }
        }
        else
        {
            rb.linearDamping = 0; // En el aire no debería haber drag
        }
    }

    private void UpdateSpeedText()
    {
        // Obtener la velocidad actual (magnitud de la velocidad del Rigidbody)
        float currentSpeed = rb.linearVelocity.magnitude;

        // Actualizar la velocidad máxima registrada si la velocidad actual es mayor
        if (currentSpeed > highestSpeedRecorded)
        {
            highestSpeedRecorded = currentSpeed;
        }

        // Mostrar la velocidad actual y la máxima registrada en la UI
        speedText.text = "Speed: " + currentSpeed.ToString("F1") + " / " + highestSpeedRecorded.ToString("F1");
    }


    private void FixedUpdate()
    {
        MovePlayer();
        RotatePlayer();
    }

    private void RotatePlayer()
    {
        rb.MoveRotation(Quaternion.Euler(0, orientation.eulerAngles.y, 0));
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // when to jump
        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void StateHandler()
    {
        // Mode - Freeze
        if (dashing)
        {
            state = MovementState.freeze;
            moveSpeed = 0;
            rb.linearVelocity = Vector3.zero;
        }

        // Mode - Swinging
        else if (swinging)
        {
            state = MovementState.swinging;
            moveSpeed = swingSpeed;
        }

        // Mode - Dashing
        else if (dashing)
        {
            state = MovementState.dashing;
            desiredMoveSpeed = dashSpeed;
            speedChangerFactor = dashSpeedChangeFactor;
        }

        // Mode - Wallrunning
        else if (wallrunning)
        {
            state = MovementState.wallrunning;
            desiredMoveSpeed = wallrunSpeed;
            highestSpeedRecorded = wallrunSpeed;
        }
        
        // Mode - Sliding
        else if (sliding)
        {
            highestSpeedRecorded = slideSpeed;
            state = MovementState.sliding;
            if (OnSlope() && rb.linearVelocity.y < 0.1f)
                desiredMoveSpeed = slideSpeed;
            else
                desiredMoveSpeed = walkSpeed;
        }

        // Mode - idle
        else if (grounded && horizontalInput == 0 && verticalInput == 0)
        {
            state = MovementState.idle; // Idle state
            desiredMoveSpeed = 0;
        }

        // Mode - Walking
        else if (grounded && (horizontalInput != 0 || verticalInput != 0))
        {
            highestSpeedRecorded = walkSpeed;
            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        // Mode - Air
        else
        {
            state = MovementState.air;
            if(desiredMoveSpeed < walkSpeed)
            {
                desiredMoveSpeed =  walkSpeed;
            }
            else
            {
                desiredMoveSpeed = walkSpeed;
            }

            bool desiredMoveSpeedHasChanged = desiredMoveSpeed != lastDesiredMoveSpeed;
            if(lastState == MovementState.dashing)
            {
                keepMomentum = true;
            }

            if(desiredMoveSpeedHasChanged)
            {
                if(keepMomentum)
                {
                    StopAllCoroutines();
                    StartCoroutine(SmoothlyLerpMoveSpeed());
                }
                else
                {
                    StopAllCoroutines();
                    moveSpeed = desiredMoveSpeed;
                }
            }

            lastDesiredMoveSpeed = desiredMoveSpeed;
            lastState = state;
        }

        // Check if desiredMoveSpeed has changed drastically
        if (Mathf.Abs(desiredMoveSpeed - lastDesiredMoveSpeed) > 4f && moveSpeed != 0)
        {
            StopAllCoroutines();
            StartCoroutine(SmoothlyLerpMoveSpeed());
        }
        else
        {
            moveSpeed = desiredMoveSpeed;
        }

        lastDesiredMoveSpeed = desiredMoveSpeed;
    }

    private float speedChangerFactor;
    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        // Smoothly lerp movementSpeed to desired value
        float time = 0;
        float difference = Mathf.Abs(desiredMoveSpeed - moveSpeed);
        float startValue = moveSpeed;
        float boostFactor = speedChangerFactor;

        while (time < difference)
        {
            moveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);
            time += Time.deltaTime * boostFactor;
            yield return null;
        }

        moveSpeed = desiredMoveSpeed;
        speedChangerFactor = 1f;
        keepMomentum = false;
    }

    private void MovePlayer()
    {
        if(activeGrapple) return;

        // Calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // On slope
        if (OnSlope() && !exitingSlope)
        {
            rb.AddForce(GetSlopeMoveDirection(moveDirection) * moveSpeed * 20f, ForceMode.Force);

            if (rb.linearVelocity.y > 0)
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
        }
        // On ground
        else if (grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        // In air
        else if (!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
        }

        // Apply platform movement
        if (platform != null)
        {
            Vector3 relativePlatformMovement = platform.GetComponent<Rigidbody>().linearVelocity * Time.fixedDeltaTime;
            rb.position += relativePlatformMovement;
        }
    }

    private void SpeedControl()
    {
        if(activeGrapple) return;

        // Limitar la velocidad en la pendiente
        if (OnSlope() && !exitingSlope)
        {
            if (rb.linearVelocity.magnitude > moveSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
            }
        }
        // Limitar la velocidad en el suelo o en el aire
        else
        {
            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            // Limitar la velocidad si es necesario
            if (flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
            }
            // Asegurar que el personaje desacelere cuando no haya input de movimiento
            else if (flatVel.magnitude < moveSpeed && grounded && (horizontalInput == 0 && verticalInput == 0))
            {
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.deltaTime * groundDrag);
            }
        }

        // Limitar la velocidad vertical si es necesario
        if (maxYSpeed != 0 && rb.linearVelocity.y > maxYSpeed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, maxYSpeed, rb.linearVelocity.z);
        }
    }

    private void Jump()
    {
        exitingSlope = true;
        // Reset y velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
        exitingSlope = false;
    }

    public bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }
        return false;
    }

    public Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        return Vector3.ProjectOnPlane(direction, slopeHit.normal).normalized;
    }

    private bool enableMovementOnNextTouch;

    public void ResetRestrictions()
    {
        activeGrapple = false;
        cam.DoFov(85f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(enableMovementOnNextTouch)
        {
            enableMovementOnNextTouch = false;
            ResetRestrictions();

            GetComponent<Grappling>().StopGrapple();
        }

        if (collision.gameObject.CompareTag("Platform"))
        {
            platform = collision.transform;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            platform = null;
        }
    }

    public Vector3 CalculateJumpVelocity(Vector3 startPoint, Vector3 endPoint, float trajectoryHeight)
    {
        float gravity = Physics.gravity.y;
        float displacementY = endPoint.y - startPoint.y;
        Vector3 displacementXZ = new Vector3(endPoint.x - startPoint.x, 0f, endPoint.z - startPoint.z);

        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * trajectoryHeight);
        Vector3 velocityXZ = displacementXZ / (Mathf.Sqrt(-2 * trajectoryHeight / gravity) + Mathf.Sqrt(2 * (displacementY - trajectoryHeight) / gravity));

        return velocityXZ + velocityY;
    }

    public void JumpToPosition(Vector3 targetPosition, float trajectoryHeight)
    {
        activeGrapple = true;
        velocityToSet = CalculateJumpVelocity(transform.position, targetPosition, trajectoryHeight);
        Invoke(nameof(SetVelocity), 0.1f);
        
    }

    public Vector3 velocityToSet;

    private void SetVelocity()
    {
        enableMovementOnNextTouch = true;
        rb.linearVelocity = velocityToSet;

        cam.DoFov(grappleFov);
    }
}