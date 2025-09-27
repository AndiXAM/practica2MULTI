using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public GameObject[] playerPrefabs; // Массив префабов игроков
    public Transform[] spawnPoints;    // Массив точек спавна

    public float gameTime = 60f; // Время игры в секундах
    private bool gameEnded = false;
    private float timer;

    void Start()
    {
        // Получаем количество игроков из сцены выбора
        int playerCount = PlayerSelectManager.numberOfPlayers;

        // Если игра запущена напрямую (без выбора игроков), используем значение по умолчанию
        if (playerCount == 0) playerCount = 2;

        SpawnPlayers(playerCount);
        SetupCameras(playerCount);

        timer = gameTime;
    }

    void Update()
    {
        // Таймер на основе Update
        if (!gameEnded)
        {
            timer -= Time.deltaTime;
            
            if (timer <= 0f)
            {
                EndGame();
            }
        }
    }

    void SpawnPlayers(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Instantiate(playerPrefabs[i], spawnPoints[i].position, spawnPoints[i].rotation);
        }
    }

    void SetupCameras(int count)
    {
        switch (count)
        {
            case 2:
                SetupSplitScreen(2, new Rect[] {
                    new Rect(0, 0, 0.5f, 1),
                    new Rect(0.5f, 0, 0.5f, 1)
                });
                break;
            case 3:
                SetupSplitScreen(3, new Rect[] {
                    new Rect(0, 0.5f, 0.5f, 0.5f),
                    new Rect(0.5f, 0.5f, 0.5f, 0.5f),
                    new Rect(0.25f, 0, 0.5f, 0.5f)
                });
                break;
            case 4:
                SetupSplitScreen(4, new Rect[] {
                    new Rect(0, 0.5f, 0.5f, 0.5f),
                    new Rect(0.5f, 0.5f, 0.5f, 0.5f),
                    new Rect(0, 0, 0.5f, 0.5f),
                    new Rect(0.5f, 0, 0.5f, 0.5f)
                });
                break;
        }
    }

    void SetupSplitScreen(int count, Rect[] viewports)
    {
        // Находим всех игроков в сцене по общему тегу "Player"
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");

        // Создаем массив для камер
        Camera[] playerCameras = new Camera[count];

        // Для каждого игрока находим камеру и добавляем в массив
        for (int i = 0; i < Mathf.Min(count, playerObjects.Length); i++)
        {
            playerCameras[i] = playerObjects[i].GetComponentInChildren<Camera>();

            // Также отключаем Audio Listener у всех камер, кроме первой
            if (i > 0)
            {
                AudioListener audioListener = playerCameras[i].GetComponent<AudioListener>();
                if (audioListener != null)
                {
                    audioListener.enabled = false;
                }
            }
        }

        // Устанавливаем вьюпорты для камер
        for (int i = 0; i < count; i++)
        {
            if (playerCameras[i] != null)
            {
                playerCameras[i].rect = viewports[i];
            }
        }
    }
    
    void EndGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        
        // Сохраняем очки игроков
        SavePlayerScores();
        
        // Переходим на сцену результатов
        SceneManager.LoadScene("ResultsScene");
    }
    
    void SavePlayerScores()
    {
        // Находим всех игроков в сцене
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");

        PlayerPrefs.SetInt("NumberOfPlayers", PlayerSelectManager.numberOfPlayers);
        
        // Сохраняем очки каждого игрока
        foreach (GameObject playerObject in playerObjects)
        {
            PlayerController player = playerObject.GetComponent<PlayerController>();
            if (player != null)
            {
                string key = "Player" + player.playerNumber + "Score";
                PlayerPrefs.SetInt(key, player.GetScore());
            }
        }
        
        PlayerPrefs.Save();
    }
}