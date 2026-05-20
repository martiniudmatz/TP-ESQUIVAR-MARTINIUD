using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static bool gameOver = false;
    public TextMeshProUGUI timerText;
    private float elapsedTime = 0f;

    void Update()
    {
        if (!gameOver)
        {
            elapsedTime += Time.deltaTime;
            timerText.text = elapsedTime.ToString("F2") + "s";
        }
    }

    public static void TriggerGameOver()
    {
        gameOver = true;
    }
}