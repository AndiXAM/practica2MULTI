using UnityEngine;

public class CollectibleSphere : MonoBehaviour
{
    public int pointsValue = 1; // Количество очков за сбор
    
    void OnTriggerEnter(Collider other)
{
    // Проверяем, что столкнулся игрок
    if (other.CompareTag("Player"))
    {
        // Получаем компонент игрока
        PlayerController player = other.GetComponent<PlayerController>();
        
        if (player != null)
        {
            // Добавляем очки игроку
            player.AddPoints(pointsValue);
            
            // Уничтожаем сферу
            Destroy(gameObject);
        }
    }
}
}