using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private RectTransform healthBarFill;
    [SerializeField] private GameManager gameManager;

    private int currentHealth;
    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        UpdateUI();

        if (currentHealth <= 0)
        {
            isDead = true;
            gameManager.GameOver();
        }
    }

    private void UpdateUI()
    {
        healthText.text = "HEALTH: " + currentHealth;

        float ratio = (float)currentHealth / maxHealth;
        healthBarFill.anchorMax = new Vector2(ratio, 1f);
        healthBarFill.gameObject.SetActive(ratio > 0f);
    }
}