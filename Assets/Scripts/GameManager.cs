using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private float restartDelay = 10f;

    private bool hasResult;
    private bool ownsPause;

    public void GameOver()
    {
        if (hasResult) return;
        hasResult = true;
        StartCoroutine(GameOverRoutine());
    }

    public bool TryShowLevelResult(string message)
    {
        if (hasResult) return false;

        hasResult = true;
        ShowResult(message);
        return true;
    }

    private IEnumerator GameOverRoutine()
    {
        int sceneIndex = gameObject.scene.buildIndex;
        if (sceneIndex < 0)
        {
            ShowResult("DERROTA\nEscena no disponible para reiniciar");
            Debug.LogError($"La escena '{gameObject.scene.path}' no está en la lista de compilación.", this);
            yield break;
        }

        ownsPause = true;
        Time.timeScale = 0f;
        double restartAt = Time.realtimeSinceStartupAsDouble + restartDelay;
        for (int seconds = Mathf.CeilToInt(restartDelay); seconds > 0;)
        {
            ShowResult($"DERROTA\nReinicio en {seconds}");
            yield return null;
            seconds = Mathf.CeilToInt((float)(restartAt - Time.realtimeSinceStartupAsDouble));
        }

        RestoreTime();
        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);
    }

    private void ShowResult(string message)
    {
        gameOverText.text = message;
        gameOverText.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        RestoreTime();
    }

    private void RestoreTime()
    {
        if (!ownsPause) return;

        ownsPause = false;
        Time.timeScale = 1f;
    }
}
