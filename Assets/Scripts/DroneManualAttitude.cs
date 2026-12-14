using UnityEngine;
using simulationcourse;

public class DroneManualAttitude : MonoBehaviour
{
    public Rigidbody rb;
    public float torquePower = 5f;

    void FixedUpdate()
    {
        if (rb == null) return;
        
        float pitch = Input.GetAxis("Vertical");    
        float roll = Input.GetAxis("Horizontal");   
        float yaw = 0f;
        if (Input.GetKey(KeyCode.Q)) yaw = 1f;
        if (Input.GetKey(KeyCode.E)) yaw = -1f;

        Vector3 torque = new Vector3(pitch, yaw, -roll) * torquePower;
        rb.AddRelativeTorque(torque, ForceMode.Force);
    }
}