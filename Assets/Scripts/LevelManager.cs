using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(GameManager))]
public sealed class LevelManager : MonoBehaviour
{
    [SerializeField] private string nextScenePath;
    [SerializeField, Min(0f)] private float transitionDelay = 4f;
    [SerializeField] private GameObject victoryEffect;
    [SerializeField] private LevelExit requiredExit;

    private readonly HashSet<Enemy> livingEnemies = new();
    private GameManager gameManager;
    private int pendingEnemies;
    private bool hasDefeatedEnemy;
    private bool completionResolved;
    public int LivingCount => livingEnemies.Count;
    public int PendingCount => pendingEnemies;

    private void Start()
    {
        gameManager = GetComponent<GameManager>();
        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            RegisterEnemy(enemy);
    }

    public bool RegisterEnemy(Enemy enemy)
    {
        if (completionResolved || enemy == null || enemy.IsDead ||
            enemy.gameObject.scene != gameObject.scene || !livingEnemies.Add(enemy))
            return false;

        enemy.Level = this;
        return true;
    }

    // Reserve planned enemies before the current wave can be cleared.
    public bool ReserveEnemies(int count)
    {
        if (completionResolved || count <= 0 || count > int.MaxValue - pendingEnemies)
            return false;

        pendingEnemies += count;
        return true;
    }

    // Call immediately after instantiation. A duplicate cannot consume a reservation.
    public bool RegisterSpawnedEnemy(Enemy enemy)
    {
        if (pendingEnemies == 0 || !RegisterEnemy(enemy)) return false;

        pendingEnemies--;
        return true;
    }

    internal void ReportDeath(Enemy enemy)
    {
        if (livingEnemies.Remove(enemy)) hasDefeatedEnemy = true;
    }

    private void LateUpdate()
    {
        if (requiredExit == null) TryComplete();
    }

    internal void TryCompleteAtExit(LevelExit exit)
    {
        if (exit == requiredExit) TryComplete();
    }

    private void TryComplete()
    {
        if (gameManager == null || completionResolved || !hasDefeatedEnemy ||
            livingEnemies.Count > 0 || pendingEnemies > 0)
            return;

        completionResolved = true;
        bool isFinalLevel = string.IsNullOrEmpty(nextScenePath);
        string message = isFinalLevel ? "¡VICTORIA FINAL!" : "¡NIVEL COMPLETADO!";
        if (!gameManager.TryShowLevelResult(message)) return;
        if (victoryEffect != null) victoryEffect.SetActive(true);
        if (isFinalLevel) return;

        StartCoroutine(LoadNextLevel());
    }

    private IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(transitionDelay);

        if (SceneUtility.GetBuildIndexByScenePath(nextScenePath) < 0)
        {
            Debug.LogError($"La escena de destino '{nextScenePath}' no está en la lista de compilación.", this);
            yield break;
        }

        SceneManager.LoadScene(nextScenePath, LoadSceneMode.Single);
    }
}
