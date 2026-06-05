using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformBehaviour : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float travelTime;
    private Rigidbody rb;
    private Vector3 currentPos;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component missing from this GameObject.");
        }
    }

    void FixedUpdate()
    {
        if (startPoint == null || endPoint == null)
        {
            Debug.LogError("StartPoint or EndPoint is not assigned.");
            return;
        }

        // Calculate the position
        float t = Mathf.Cos(Time.time / travelTime * Mathf.PI * 2) * -.5f + .5f;
        currentPos = Vector3.Lerp(startPoint.position, endPoint.position, t);

        // Validate the position
        if (!float.IsNaN(currentPos.x) && !float.IsNaN(currentPos.y) && !float.IsNaN(currentPos.z))
        {
            rb.MovePosition(currentPos);
        }
        else
        {
            Debug.LogError("Calculated position is NaN.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                // Attach the player to the platform
                other.transform.SetParent(transform);
                cc.detectCollisions = false;  // Disable collision detection temporarily
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                // Detach the player from the platform
                other.transform.SetParent(null);
                cc.detectCollisions = true;   // Enable collision detection
            }
        }
    }
}
