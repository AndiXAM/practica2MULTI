using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSelectManager : MonoBehaviour
{
    // Статическая переменная для передачи данных между сценами
    public static int numberOfPlayers;

    public void SetPlayers(int count)
    {
        numberOfPlayers = count;
        SceneManager.LoadScene("SampleScene"); // Замените на имя вашей игровой сцены
    }
}