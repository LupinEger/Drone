using UnityEngine;

public class DroneCamera : MonoBehaviour
{
    public Transform target;          
    public Vector3 offset = new Vector3(0f, 2.5f, -6f); 
    public float smoothSpeed = 8f;
    public bool lookAtDrone = true;

    void LateUpdate()
    {
        if (target == null) return;

        
        Vector3 desiredPos = target.position + target.rotation * offset;

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);

        if (lookAtDrone)
            transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}