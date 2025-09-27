using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultsManager : MonoBehaviour
{
    public TextMeshProUGUI player1ScoreText;
    public TextMeshProUGUI player2ScoreText;
    public TextMeshProUGUI player3ScoreText;
    public TextMeshProUGUI player4ScoreText;

    void Start()
    {
        // Загружаем и отображ аем очки
        DisplayScores();
    }
//"Player 4: " + PlayerPrefs.GetInt("Player4Score", 0)
    void DisplayScores()
    {
        // Получаем количество игроков
        int numberOfPlayers = PlayerPrefs.GetInt("NumberOfPlayers", 0);
        
        // Отображаем всех игроков
        for (int i = 1; i <= numberOfPlayers; i++)
        {
            // Всегда получаем значение, даже если оно 0
            int score = PlayerPrefs.GetInt("Player" + i + "Score", 0);
            
            // Находим текстовый элемент и обновляем его
            TextMeshProUGUI scoreText = GetScoreTextByIndex(i);
            if (scoreText != null)
            {
                scoreText.text = "Player " + i + ": " + score;
                scoreText.gameObject.SetActive(true);
            }
        }
        
        // Скрываем неиспользуемые текстовые элементы
        for (int i = numberOfPlayers + 1; i <= 4; i++)
        {
            TextMeshProUGUI scoreText = GetScoreTextByIndex(i);
            if (scoreText != null)
            {
                scoreText.gameObject.SetActive(false);
            }
        }
    }

    TextMeshProUGUI GetScoreTextByIndex(int index)
    {
        switch (index)
        {
            case 1: return player1ScoreText;
            case 2: return player2ScoreText;
            case 3: return player3ScoreText;
            case 4: return player4ScoreText;
            default: return null;
        }
    }

    public void BackToMenu()
    {
        ResetPlayerScores();
        SceneManager.LoadScene("MainScene");
    }
    
    void ResetPlayerScores()
    {
    // Удаляем все сохраненные очки
    PlayerPrefs.DeleteKey("Player1Score");
    PlayerPrefs.DeleteKey("Player2Score");
    PlayerPrefs.DeleteKey("Player3Score");
    PlayerPrefs.DeleteKey("Player4Score");
    
    // Сохраняем изменения
    PlayerPrefs.Save();
    
    Debug.Log("Player scores have been reset");
    }
}