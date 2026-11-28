using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private float restartDelay = 10f;

    private bool isGameOver;

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        Time.timeScale = 0f;
        gameOverText.gameObject.SetActive(true);

        float remaining = restartDelay;
        while (remaining > 0f)
        {
            gameOverText.text = "GAME OVER\nRestarting in " + Mathf.CeilToInt(remaining);
            yield return null;
            remaining -= Time.unscaledDeltaTime;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}