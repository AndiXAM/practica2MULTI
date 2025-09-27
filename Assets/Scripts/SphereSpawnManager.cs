using UnityEngine;
using System.Collections;

public class SphereSpawnManager : MonoBehaviour
{
    public GameObject spherePrefab;
    public Transform[] spawnPoints; // Массив точек спавна (создайте Empty objects)
    public float spawnInterval = 3f; // Интервал между спавном сфер
    
    private void Start()
    {
        StartCoroutine(SpawnSpheres());
    }
    
    IEnumerator SpawnSpheres()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            // Выбираем случайную точку спавна
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[randomIndex];
            
            // Генерируем случайное смещение в радиусе 1 метра (только X и Z)
            Vector2 randomCircle = Random.insideUnitCircle; // Получаем случайную точку в круге радиусом 1
            Vector3 randomOffset = new Vector3(randomCircle.x, 0f, randomCircle.y);
            
            // Создаем сферу со случайным смещением
            Instantiate(spherePrefab, spawnPoint.position + randomOffset, Quaternion.identity);
        }
    }
}