using UnityEngine;
using System.Collections;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System;

public class FirebaseManager : MonoBehaviour
{
    [SerializeField] private string databaseUrl = "https://practica1-50290-default-rtdb.firebaseio.com/";

    public TMP_InputField inputField;
    public TMP_Text leaderboardText;
    public TMP_Text playerRankText;

    private string lastSubmittedPlayerName;
    private int lastSubmittedPlayerScore;
    private int lastSubmittedPlayersCount;
    private bool showPlayerRank = false; // Флаг для определения, нужно ли показывать позицию игрока

    void Start()
    {
        // При старте загружаем таблицу без показа позиции игрока
        showPlayerRank = false;
        StartCoroutine(FetchLeaderboard());
    }

    public void SendPostData()
    {
        string playerName = inputField.text; 
        int maxScore = GetMaxPlayerScore();
        int numberOfPlayers = PlayerPrefs.GetInt("NumberOfPlayers", 0);
        
        // Сохраняем данные последнего отправленного игрока
        lastSubmittedPlayerName = playerName;
        lastSubmittedPlayerScore = maxScore;
        lastSubmittedPlayersCount = numberOfPlayers;
        showPlayerRank = true; // Устанавливаем флаг для показа позиции игрока
        
        StartCoroutine(PostData(playerName, maxScore, numberOfPlayers));
        
        // Обновляем таблицу после отправки данных
        StartCoroutine(FetchLeaderboard());
    }

    private int GetMaxPlayerScore()
    {
        int maxScore = 0;
        int numberOfPlayers = PlayerPrefs.GetInt("NumberOfPlayers", 0);
        
        for (int i = 1; i <= numberOfPlayers; i++)
        {
            int playerScore = PlayerPrefs.GetInt("Player" + i + "Score", 0);
            if (playerScore > maxScore)
            {
                maxScore = playerScore;
            }
        }
        
        Debug.Log("Max score found: " + maxScore);
        return maxScore;
    }

    public IEnumerator PostData(string name, int score, int playersCount)
    {
        string jsonData = $"{{\"name\":\"{name}\",\"score\":{score},\"playersCount\":{playersCount}}}";

        var request = new UnityEngine.Networking.UnityWebRequest(
            databaseUrl + "entries.json",
            "POST"
        );

        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            Debug.Log("Data sent successfully! Response: " + request.downloadHandler.text);
        }
    }

    public IEnumerator FetchLeaderboard()
    {
        var request = new UnityEngine.Networking.UnityWebRequest(
            databaseUrl + "entries.json",
            "GET"
        );

        request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();

        yield return request.SendWebRequest();

        if (request.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error fetching leaderboard: " + request.error);
            leaderboardText.text = "Ошибка загрузки таблицы лидеров";
            playerRankText.text = "";
        }
        else
        {
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Leaderboard data: " + jsonResponse);
            
            // Получаем текущее количество игроков
            int currentPlayersCount = PlayerPrefs.GetInt("NumberOfPlayers", 0);
            Debug.Log("Current players count from PlayerPrefs: " + currentPlayersCount);
            DisplayLeaderboard(jsonResponse, currentPlayersCount);
        }
    }

    private void DisplayLeaderboard(string jsonData, int currentPlayersCount)
    {
        if (jsonData == "null" || string.IsNullOrEmpty(jsonData) || jsonData == "{}")
        {
            leaderboardText.text = "Пока нет записей в таблице лидеров";
            playerRankText.text = "";
            return;
        }

        try
        {
            List<PlayerData> playersList = ParseFirebaseJson(jsonData);
            
            if (playersList == null || playersList.Count == 0)
            {
                leaderboardText.text = "Нет данных для отображения";
                playerRankText.text = "";
                return;
            }

            // Фильтруем игроков по текущему количеству игроков
            var filteredPlayers = playersList
                .Where(p => p.playersCount == currentPlayersCount)
                .ToList();
                
            if (filteredPlayers.Count == 0)
            {
                leaderboardText.text = $"Нет записей для режима с {currentPlayersCount} игроками";
                playerRankText.text = "";
                return;
            }

            // Сортируем по убыванию очков
            var sortedPlayers = filteredPlayers
                .OrderByDescending(p => p.score)
                .ToList();

            // Отображаем топ-10
            var topPlayers = sortedPlayers.Take(10).ToList();
            string leaderboardString = $"ТОП-10 ИГРОКОВ ({currentPlayersCount} игрока)\n\n";
            
            for (int i = 0; i < topPlayers.Count; i++)
            {
                leaderboardString += $"{i + 1}. {topPlayers[i].name} - {topPlayers[i].score} очков\n";
            }

            leaderboardText.text = leaderboardString;

            // Проверяем, нужно ли отображать позицию игрока
            if (showPlayerRank)
            {
                DisplayPlayerRank(sortedPlayers);
            }
            else
            {
                playerRankText.text = ""; // Очищаем, если не нужно показывать
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error parsing leaderboard data: " + e.Message);
            leaderboardText.text = "Ошибка загрузки данных\nПопробуйте обновить";
            playerRankText.text = "";
        }
    }

    // Метод для отображения позиции игрока
    private void DisplayPlayerRank(List<PlayerData> sortedPlayers)
    {
        try
        {
            // Находим позицию игрока в списке
            int playerIndex = -1;
            for (int i = 0; i < sortedPlayers.Count; i++)
            {
                if (sortedPlayers[i].name == lastSubmittedPlayerName && 
                    sortedPlayers[i].score == lastSubmittedPlayerScore && 
                    sortedPlayers[i].playersCount == lastSubmittedPlayersCount)
                {
                    playerIndex = i;
                    break;
                }
            }

            // Если игрок не найден или в топ-10, не показываем дополнительную информацию
            if (playerIndex == -1 || playerIndex < 10)
            {
                playerRankText.text = "";
                
                // Если игрок в топ-10, показываем сообщение об этом
                if (playerIndex >= 0 && playerIndex < 10)
                {
                    playerRankText.text = $"Поздравляем! Вы в топ-10! Ваше место: {playerIndex + 1}";
                }
                
                return;
            }

            // Определяем диапазон игроков для отображения (3 выше, текущий, 3 ниже)
            int startIndex = Math.Max(0, playerIndex - 3);
            int endIndex = Math.Min(sortedPlayers.Count - 1, playerIndex + 3);
            
            // Если мы близко к началу списка, показываем больше игроков после
            if (startIndex == 0 && endIndex - startIndex < 6)
            {
                endIndex = Math.Min(sortedPlayers.Count - 1, 6);
            }
            // Если мы близко к концу списка, показываем больше игроков до
            else if (endIndex == sortedPlayers.Count - 1 && endIndex - startIndex < 6)
            {
                startIndex = Math.Max(0, endIndex - 6);
            }

            // Формируем текст с позициями игроков
            string rankString = "ВАША ПОЗИЦИЯ В ТАБЛИЦЕ\n\n";
            
            for (int i = startIndex; i <= endIndex; i++)
            {
                string playerLine = $"{i + 1}. {sortedPlayers[i].name} - {sortedPlayers[i].score} очков";
                
                // Выделяем текущего игрока
                if (i == playerIndex)
                {
                    playerLine = $"→ {playerLine} ←";
                }
                
                rankString += playerLine + "\n";
            }

            playerRankText.text = rankString;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error displaying player rank: " + e.Message);
            playerRankText.text = "";
        }
    }

    // Метод для ручного обновления таблицы (по кнопке)
    public void RefreshLeaderboardManual()
    {
        // При ручном обновлении не показываем позицию игрока
        showPlayerRank = false;
        playerRankText.text = "";
        
        StartCoroutine(FetchLeaderboard());
    }

    [System.Serializable]
    public class PlayerData
    {
        public string name;
        public int score;
        public int playersCount;
    }

    // Простой парсинг JSON Firebase через строковые операции
    private List<PlayerData> ParseFirebaseJson(string jsonData)
    {
        List<PlayerData> players = new List<PlayerData>();
        
        if (string.IsNullOrEmpty(jsonData) || jsonData == "{}" || jsonData == "null")
            return players;
        
        try
        {
            // Убираем внешние фигурные скобки
            string cleanJson = jsonData.Trim('{', '}');
            
            // Разделяем записи по },{
            string[] entries = cleanJson.Split(new string[] {"},\""}, StringSplitOptions.RemoveEmptyEntries);
            
            for (int i = 0; i < entries.Length; i++)
            {
                try
                {
                    string entry = entries[i];
                    
                    // Если это не первая запись, добавим пропущенную кавычку в начало
                    if (i > 0 && !entry.StartsWith("\""))
                        entry = "\"" + entry;
                    
                    // Ищем начало данных после двоеточия
                    int colonIndex = entry.IndexOf(':');
                    if (colonIndex > 0)
                    {
                        string dataPart = entry.Substring(colonIndex + 1);
                        
                        // Убедимся, что у нас есть закрывающая скобка
                        if (!dataPart.Contains("}"))
                        {
                            dataPart += "}";
                        }
                        else if (!dataPart.Trim().EndsWith("}"))
                        {
                            // Если есть скобка, но не в конце, обрежем до нее
                            int lastBracket = dataPart.LastIndexOf('}');
                            if (lastBracket > 0)
                                dataPart = dataPart.Substring(0, lastBracket + 1);
                        }
                        
                        // Парсим данные игрока
                        PlayerData player = ParsePlayerData(dataPart);
                        if (player != null && !string.IsNullOrEmpty(player.name))
                        {
                            players.Add(player);
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning("Error parsing entry " + i + ": " + e.Message);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Error in ParseFirebaseJson: " + e.Message);
        }
        
        return players;
    }

    // Парсим данные отдельного игрока
    private PlayerData ParsePlayerData(string json)
    {
        try
        {
            PlayerData player = new PlayerData();
            
            // Извлекаем имя
            int nameStart = json.IndexOf("\"name\":\"") + 8;
            if (nameStart >= 8)
            {
                int nameEnd = json.IndexOf("\"", nameStart);
                if (nameEnd > nameStart)
                {
                    player.name = json.Substring(nameStart, nameEnd - nameStart);
                }
            }
            
            // Извлекаем очки
            int scoreStart = json.IndexOf("\"score\":") + 8;
            if (scoreStart >= 8)
            {
                int scoreEnd = json.IndexOf(",", scoreStart);
                if (scoreEnd == -1) 
                    scoreEnd = json.IndexOf("}", scoreStart);
                
                if (scoreEnd > scoreStart)
                {
                    string scoreStr = json.Substring(scoreStart, scoreEnd - scoreStart).Trim();
                    
                    // Убедимся, что это число
                    scoreStr = new string(scoreStr.Where(c => char.IsDigit(c)).ToArray());
                    
                    if (int.TryParse(scoreStr, out int score))
                    {
                        player.score = score;
                    }
                }
            }
            
            // Извлекаем количество игроков
            int countStart = json.IndexOf("\"playersCount\":") + 15;
            if (countStart >= 15)
            {
                int countEnd = json.IndexOf(",", countStart);
                if (countEnd == -1) 
                    countEnd = json.IndexOf("}", countStart);
                
                if (countEnd > countStart)
                {
                    string countStr = json.Substring(countStart, countEnd - countStart).Trim();
                    if (int.TryParse(countStr, out int count))
                    {
                        player.playersCount = count;
                    }
                }
            }
            
            return player;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Error parsing player data: " + e.Message);
            return null;
        }
    }

    public void RefreshLeaderboard()
    {
        StartCoroutine(FetchLeaderboard());
    }
}