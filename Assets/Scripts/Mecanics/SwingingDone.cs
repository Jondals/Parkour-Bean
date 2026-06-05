using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwingingDone : MonoBehaviour {
    [Header("References")]
    public LineRenderer lr;  // LineRenderer para el swinging
    public Transform gunTip, cam, player;
    public LayerMask whatIsGrappleable;
    public PlayerMovement pm;

    [Header("Swinging")]
    private float maxSwingDistance = 25f;
    private Vector3 swingPoint;
    private SpringJoint joint;
    public float maxSwingAngle = 60f;  // Ángulo máximo permitido para el swinging

    [Header("OdmGear")]
    public Transform orientation;
    public Rigidbody rb;
    public float horizontalThrustForce;
    public float forwardThrustForce;
    public float extendCableSpeed;
    public float horizontalSpeedMultiplier = 1.0f;

    [Header("Prediction")]
    public RaycastHit predictionHit;
    public float predictionSphereCastRadius;
    public Transform predictionPoint;

    [Header("Input")]
    public KeyCode swingKey = KeyCode.Mouse0;
    public KeyCode extendCableKey = KeyCode.LeftShift;  // Tecla para alargar la cuerda
    public KeyCode maintainCableKey = KeyCode.S;  // Tecla para mantener la longitud actual
    public KeyCode retractCableKey = KeyCode.Space;  // Tecla para recoger la cuerda

    private Vector3 currentSwingPosition;

    private void Start()
    {
        enabled = false;
    }

    private void Update() {
        if (Input.GetKeyDown(swingKey)) StartSwing();
        if (Input.GetKeyUp(swingKey)) StopSwing();

        CheckForSwingPoints();

        if (joint != null) {
            OdmGearMovement();
            RestrictSwingAngle();  // Verificar ángulo en cada frame
        }
    }

    private void LateUpdate() {
        DrawRope();
    }

    private void CheckForSwingPoints() {
        if (joint != null) return;

        RaycastHit sphereCastHit;
        Physics.SphereCast(cam.position, predictionSphereCastRadius, cam.forward, 
                            out sphereCastHit, maxSwingDistance, whatIsGrappleable);

        RaycastHit raycastHit;
        Physics.Raycast(cam.position, cam.forward, 
                            out raycastHit, maxSwingDistance, whatIsGrappleable);

        Vector3 realHitPoint;

        if (raycastHit.point != Vector3.zero)
            realHitPoint = raycastHit.point;
        else if (sphereCastHit.point != Vector3.zero)
            realHitPoint = sphereCastHit.point;
        else
            realHitPoint = Vector3.zero;

        if (realHitPoint != Vector3.zero) {
            predictionPoint.gameObject.SetActive(true);
            predictionPoint.position = realHitPoint;
        } else {
            predictionPoint.gameObject.SetActive(false);
        }

        predictionHit = raycastHit.point == Vector3.zero ? sphereCastHit : raycastHit;
    }

    private void StartSwing() {
        if (predictionHit.point == Vector3.zero) return;

        if (GetComponent<Grappling>() != null)
            GetComponent<Grappling>().StopGrapple();
        pm.ResetRestrictions();

        pm.swinging = true;

        swingPoint = predictionHit.point;
        joint = player.gameObject.AddComponent<SpringJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = swingPoint;

        float distanceFromPoint = Vector3.Distance(player.position, swingPoint);

        joint.maxDistance = distanceFromPoint * 0.8f;
        joint.minDistance = distanceFromPoint * 0.25f;

        joint.spring = 4.5f;
        joint.damper = 7f;
        joint.massScale = 4.5f;

        lr.positionCount = 2;  // Configura el número de posiciones
        currentSwingPosition = gunTip.position;
        lr.SetPosition(0, gunTip.position);
        lr.SetPosition(1, gunTip.position);
    }

    public void StopSwing() {
        pm.swinging = false;

        lr.positionCount = 0;  // Desactiva el LineRenderer para swinging

        if (joint != null) {
            Destroy(joint);
        }
    }

    private void OdmGearMovement() {
        // Movimiento horizontal
        if (Input.GetKey(KeyCode.D)) 
            rb.AddForce(orientation.right * horizontalThrustForce * horizontalSpeedMultiplier * Time.deltaTime);
        if (Input.GetKey(KeyCode.A)) 
            rb.AddForce(-orientation.right * horizontalThrustForce * horizontalSpeedMultiplier * Time.deltaTime);
        if (Input.GetKey(KeyCode.W)) 
            rb.AddForce(orientation.forward * horizontalThrustForce * horizontalSpeedMultiplier * Time.deltaTime);

        // Mantener la longitud del cable
        if (Input.GetKey(maintainCableKey)) {
            // No hacer nada para mantener la longitud del cable
        }

        // Alargar el cable
        if (Input.GetKey(extendCableKey)) {
            float extendedDistanceFromPoint = Vector3.Distance(transform.position, swingPoint) + extendCableSpeed;

            joint.maxDistance = extendedDistanceFromPoint * 0.8f;
            joint.minDistance = extendedDistanceFromPoint * 0.25f;
        }

        // Recoger el cable
        if (Input.GetKey(retractCableKey)) {
            float distanceFromPoint = Vector3.Distance(transform.position, swingPoint) - extendCableSpeed;

            // Asegúrate de no permitir que la distancia mínima sea menor que un valor razonable
            distanceFromPoint = Mathf.Max(distanceFromPoint, 2f);

            joint.maxDistance = distanceFromPoint * 0.8f;
            joint.minDistance = distanceFromPoint * 0.25f;
        }

        // Movimiento hacia adelante
        if (Input.GetKey(KeyCode.Space)) {
            Vector3 directionToPoint = swingPoint - transform.position;
            rb.AddForce(directionToPoint.normalized * forwardThrustForce * Time.deltaTime);

            float distanceFromPoint = Vector3.Distance(transform.position, swingPoint);

            joint.maxDistance = distanceFromPoint * 0.8f;
            joint.minDistance = distanceFromPoint * 0.25f;
        }
    }

    private void RestrictSwingAngle() {
        if (joint == null) return;

        Vector3 directionToSwingPoint = swingPoint - transform.position;
        float angle = Vector3.Angle(directionToSwingPoint, Vector3.up);

        // Si el ángulo supera el máximo permitido, detener el swing
        if (angle > maxSwingAngle) {
            StopSwing();
        }
    }

    private void DrawRope() {
        if (joint == null) {
            if (lr.positionCount > 0) {
                lr.positionCount = 0;  // Desactiva el LineRenderer si no hay joint
            }
            return;
        }

        if (lr.positionCount != 2) {
            lr.positionCount = 2;  // Asegúrate de que hay 2 posiciones
        }

        currentSwingPosition = Vector3.Lerp(currentSwingPosition, swingPoint, Time.deltaTime * 8f);

        lr.SetPosition(0, gunTip.position);
        lr.SetPosition(1, currentSwingPosition);
    }

    public Vector3 SwingPoint {
        get { return swingPoint; }
    }

    public SpringJoint Joint {
        get { return joint; }
    }
}
