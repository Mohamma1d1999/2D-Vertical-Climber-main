using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    // ==================== VARIABLES ====================

    [Header("Health Settings")]
    public int maxHealth = 3;        // Maximum health points
    public int currentHealth;        // Current health points (public for RespawnManager)

    [Header("Heart UI")]
    public Image[] hearts;           // Array of heart images in HUD
    public Sprite fullHeart;         // Sprite for full heart
    public Sprite emptyHeart;        // Sprite for empty heart

    [Header("Invincibility")]
    private bool isInvincible = false;         // Is player currently invincible?
    private float invincibleDuration = 1.5f;   // How long invincibility lasts after damage

    // ==================== START ====================
    void Start()
    {
        // Set current health to max at start
        currentHealth = maxHealth;

        // Update heart UI to show full hearts
        UpdateHeartsUI();
    }

    // ==================== TAKE DAMAGE ====================
    public void TakeDamage(int damage)
    {
        // Ignore damage if player is invincible
        if (isInvincible) return;

        // Reduce health by damage amount
        currentHealth -= damage;

        // Clamp health between 0 and maxHealth
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Update heart UI
        UpdateHeartsUI();

        // Start invincibility frames
        isInvincible = true;
        Invoke("ResetInvincibility", invincibleDuration);

        // Check if player is dead
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // ==================== HEAL ====================
    public void Heal(int amount)
    {
        // Increase health by amount
        currentHealth += amount;

        // Clamp health between 0 and maxHealth
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Update heart UI
        UpdateHeartsUI();
    }

    // ==================== UPDATE HEARTS UI ====================
    void UpdateHeartsUI()
    {
        // Loop through all heart images
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;

            if (i < currentHealth)
                hearts[i].sprite = fullHeart;   // Show full heart
            else
                hearts[i].sprite = emptyHeart;  // Show empty heart
        }
    }

    // ==================== RESET INVINCIBILITY ====================
    void ResetInvincibility()
    {
        // Allow player to take damage again
        isInvincible = false;
    }

    // ==================== DIE ====================
    void Die()
    {
        Debug.Log("Player Died!");

        // Show death panel
        GameUIManager uiManager = FindObjectOfType<GameUIManager>();
        if (uiManager != null)
        {
            uiManager.ShowDeathPanel();
        }

        // Freeze game
        Time.timeScale = 0f;
    }
}