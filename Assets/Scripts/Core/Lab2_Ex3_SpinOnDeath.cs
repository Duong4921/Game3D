using UnityEngine;

// Đảm bảo đối tượng luôn có ConstantForce và Rigidbody
[RequireComponent(typeof(ConstantForce))]
[RequireComponent(typeof(Rigidbody))]
public class Lab2_Ex3_SpinOnDeath : MonoBehaviour
{
    public float currentHealth = 100f;
    public Vector3 spinTorque = new Vector3(0, 50f, 0); // Lực xoay

    private ConstantForce _constantForce;

    void Start()
    {
        _constantForce = GetComponent<ConstantForce>();
        // Ban đầu tắt lực xoay
        _constantForce.torque = Vector3.zero; 
    }

    void Update()
    {
        // Giả lập phím bấm để giảm máu
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(50f);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            DieAndSpin();
        }
    }

    void DieAndSpin()
    {
        // Kích hoạt lực xoay liên tục
        _constantForce.torque = spinTorque;
        Debug.Log("Nhân vật đã chết và đang xoay tròn bằng Constant Force!");
    }
}
