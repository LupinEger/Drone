using UnityEngine;
using simulationcourse;

public class DroneLift : MonoBehaviour
{
    public Rigidbody rb;
    public float maxThrust = 25f; // сила тяги вверх

    void FixedUpdate()
    {
        if (rb == null) return;

        // Газ: пробел или ЛКМ (кнопка "Jump" по умолчанию = Space)
        float gas = Input.GetAxis("Jump");
        if (gas > 0f)
        {
            // Тяга действует вдоль локального "вверх" корпуса (transform.up)
            rb.AddForce(transform.up * maxThrust * gas, ForceMode.Force);
        }
    }
}