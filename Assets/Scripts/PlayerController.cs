using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public KeyCode moveUp;
    public KeyCode moveDown;
    public KeyCode moveLeft;
    public KeyCode moveRight;

    public float moveSpeed = 10f;

    private Rigidbody rb;
    private Vector3 movement;

    public int playerNumber;

    void Start()
    {
        // Получаем ссылку на Rigidbody
        rb = GetComponent<Rigidbody>();

        // Делаем Rigidbody не вращающимся при столкновениях
        if (rb != null)
        {
            rb.freezeRotation = true;
        }
    }

    void Update()
    {
        // Сбрасываем движение каждый кадр
        movement = Vector3.zero;

        // Проверяем ввод с клавиатуры (обратите внимание на оси Z и X)
        if (Input.GetKey(moveUp)) movement += Vector3.forward; // Ось Z
        if (Input.GetKey(moveDown)) movement += Vector3.back;   // Ось Z
        if (Input.GetKey(moveLeft)) movement += Vector3.left;   // Ось X
        if (Input.GetKey(moveRight)) movement += Vector3.right; // Ось X

        // Нормализуем вектор движения, чтобы диагональное движение не было быстрее
        if (movement.magnitude > 0)
        {
            movement.Normalize();
        }
    }

    void FixedUpdate()
    {
        // Применяем движение в FixedUpdate для работы с физикой
        if (rb != null && movement != Vector3.zero)
        {
            // VelocityChange мгновенно меняет скорость, игнорируя массу. Идеально для аркадного управления.
            rb.AddForce(movement * moveSpeed, ForceMode.VelocityChange);
        }
    }

    void OnCollisionEnter(Collision collision)
{
    // Если столкнулись со стеной или другим игроком
    if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Player"))
    {
        // Небольшой отскок при столкновении
        rb.linearVelocity = Vector3.zero;
    }
}

    private int score = 0;
    
    
    
    public void AddPoints(int points)
    {
        score += points;
        Debug.Log("Player " + playerNumber + " collected a sphere! Total score: " + score);
    }
    
    public int GetScore()
    {
        return score;
    }

    
    
}