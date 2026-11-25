using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private int hitsToDestroy = 1;
    [SerializeField] private int points = 10;
    [SerializeField] private GameObject destroyEffectPrefab;
    [SerializeField] private AudioClip destroyClip;
    [SerializeField, Range(0f, 1f)] private float destroyVolume = 1f;

    private int currentHits;

    public void TakeHit()
    {
        currentHits++;

        if (currentHits >= hitsToDestroy)
        {
            DestroyObstacle();
        }
    }

    private void DestroyObstacle()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddPoints(points);
        if (destroyEffectPrefab != null)
        {
            GameObject fx = Instantiate(destroyEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 3f);
        }

        if (destroyClip != null)
            Play2D(destroyClip, destroyVolume);

        Destroy(gameObject);
    }

    private void Play2D(AudioClip clip, float volume)
    {
        GameObject go = new GameObject("TempAudio");
        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = volume;
        src.spatialBlend = 0f;
        src.Play();
        Destroy(go, clip.length + 0.1f);
    }
}