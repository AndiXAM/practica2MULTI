using UnityEngine;
using System.Collections;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System;

public class MenuLeaderboardManager : MonoBehaviour
{
    [SerializeField] private string databaseUrl = "https://practica1-50290-default-rtdb.firebaseio.com/";

    public TMP_Text leaderboardText2Players; // Для 2 игроков
    public TMP_Text leaderboardText3Players; // Для 3 игроков
    public TMP_Text leaderboardText4Players; // Для 4 игроков

    void Start()
    {
        // Загружаем данные лидерборда при старте сцены меню
        StartCoroutine(FetchAllLeaderboards());
    }

    // Метод для загрузки всех лидербордов
    public IEnumerator FetchAllLeaderboards()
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
            leaderboardText2Players.text = "Ошибка загрузки таблицы лидеров";
            leaderboardText3Players.text = "Ошибка загрузки таблицы лидеров";
            leaderboardText4Players.text = "Ошибка загрузки таблицы лидеров";
        }
        else
        {
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Leaderboard data: " + jsonResponse);
            
            // Обрабатываем данные и отображаем все три таблицы
            DisplayAllLeaderboards(jsonResponse);
        }
    }

    // Метод для отображения всех трех таблиц лидеров
    private void DisplayAllLeaderboards(string jsonData)
    {
        if (jsonData == "null" || string.IsNullOrEmpty(jsonData) || jsonData == "{}")
        {
            leaderboardText2Players.text = "Пока нет записей";
            leaderboardText3Players.text = "Пока нет записей";
            leaderboardText4Players.text = "Пока нет записей";
            return;
        }

        try
        {
            List<PlayerData> playersList = ParseFirebaseJson(jsonData);
            
            if (playersList == null || playersList.Count == 0)
            {
                leaderboardText2Players.text = "Нет данных";
                leaderboardText3Players.text = "Нет данных";
                leaderboardText4Players.text = "Нет данных";
                return;
            }

            // Создаем отдельные списки для каждого режима
            var players2 = playersList.Where(p => p.playersCount == 2).ToList();
            var players3 = playersList.Where(p => p.playersCount == 3).ToList();
            var players4 = playersList.Where(p => p.playersCount == 4).ToList();

            // Отображаем таблицы для каждого режима
            DisplayLeaderboardForMode(players2, leaderboardText2Players, 2);
            DisplayLeaderboardForMode(players3, leaderboardText3Players, 3);
            DisplayLeaderboardForMode(players4, leaderboardText4Players, 4);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error parsing leaderboard data: " + e.Message);
            leaderboardText2Players.text = "Ошибка загрузки данных";
            leaderboardText3Players.text = "Ошибка загрузки данных";
            leaderboardText4Players.text = "Ошибка загрузки данных";
        }
    }

    // Метод для отображения таблицы лидеров для конкретного режима
    private void DisplayLeaderboardForMode(List<PlayerData> players, TMP_Text textField, int playerCount)
    {
        if (players == null || players.Count == 0)
        {
            textField.text = $"Нет записей для {playerCount} игроков";
            return;
        }

        // Сортируем по убыванию очков и берем топ-10
        var topPlayers = players
            .OrderByDescending(p => p.score)
            .Take(10)
            .ToList();

        // Форматируем текст для отображения
        string leaderboardString = $"ТОП-10 ({playerCount} игрока)\n\n";
        
        for (int i = 0; i < topPlayers.Count; i++)
        {
            leaderboardString += $"{i + 1}. {topPlayers[i].name} - {topPlayers[i].score} очков\n";
        }

        textField.text = leaderboardString;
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

    // Метод для обновления таблиц по кнопке
    public void RefreshLeaderboards()
    {
        StartCoroutine(FetchAllLeaderboards());
    }
}