using UnityEngine;
using simulationcourse;

public class DroneAutoLevel : MonoBehaviour
{
    public Rigidbody rb;
    public float stabilityPower = 15f;
    public float damping = 4f;

    void FixedUpdate()
    {
        if (rb == null) return;

        
        Vector3 currentUp = transform.up;
        Vector3 targetUp = Vector3.up;

        
        Vector3 axis = Vector3.Cross(currentUp, targetUp);
        float angle = Vector3.Angle(currentUp, targetUp) * Mathf.Deg2Rad;

        
        Vector3 correction = axis * (angle * stabilityPower) - rb.angularVelocity * damping;
        rb.AddTorque(correction, ForceMode.Force);
    }
}