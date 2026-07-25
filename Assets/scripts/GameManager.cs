using UnityEngine;
using TMPro;
using System.Collections;


public class GameManager : MonoBehaviour
{
    [Header("Timer")]
    public float timeRemaining = 30f;

    public TextMeshProUGUI timerText;

    [Header("Coop")]
    public bool playerIsInsideCoop = false;

    [Header("Game Over")]
    public GameObject gameOverImage;

    public GameObject winImage;

    public bool gameEnded = false;

    public float timeBeforeGameCloses = 5f;


    void Start()
    {
        if (gameOverImage != null)
        {
            gameOverImage.SetActive(false);
        }

        if (winImage != null)
        {
            winImage.SetActive(false);
        }

        UpdateTimerText();
    }

    void Update()
    {
        if (gameEnded)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;

            UpdateTimerText();

            TimerFinished();

            return;
        }

        UpdateTimerText();
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
        }
    }

    void TimerFinished()
    {
        if (playerIsInsideCoop)
        {
            Debug.Log("win");

            GameWin();
        }
        else
        {
            Debug.Log("fail");

            GameOver();
        }
    }

    public void GameOver()
    {
        if (gameEnded)
        {
            return;
        }



        gameEnded = true;

        if (gameOverImage != null)
        {
            gameOverImage.SetActive(true);
        }

        StartCoroutine(CloseGameAfterDelay());
    }

    public void GameWin()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;

        if (winImage != null)
        {
            winImage.SetActive(true);
        }

        StartCoroutine(CloseGameAfterDelay());
    }

    IEnumerator CloseGameAfterDelay()
    {
        yield return new WaitForSeconds(timeBeforeGameCloses);

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

}