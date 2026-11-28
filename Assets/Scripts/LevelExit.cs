using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextScenePath;

    private bool isLoading;

    private void OnTriggerEnter(Collider other)
    {
        if (isLoading || Time.timeScale == 0f || !other.CompareTag("Player"))
            return;

        if (!Application.CanStreamedLevelBeLoaded(nextScenePath))
        {
            Debug.LogError($"La escena de destino '{nextScenePath}' no está disponible en la compilación.", this);
            return;
        }

        isLoading = true;
        SceneManager.LoadScene(nextScenePath, LoadSceneMode.Single);
    }
}
