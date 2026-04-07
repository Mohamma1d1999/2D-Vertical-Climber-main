using UnityEngine;
using System.Collections;

public class RespawnManager : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Transform respawnPoint;      // Where player respawns
    public float respawnDelay = 1f;     // Delay before respawning

    private PlayerMovement playerMovement;
    private PlayerHealth playerHealth;

    void Start()
    {
        // Get player components
        playerMovement = FindObjectOfType<PlayerMovement>();
        playerHealth = FindObjectOfType<PlayerHealth>();

        // Set respawn point to player start position if not assigned
        if (respawnPoint == null)
            respawnPoint = playerMovement.transform;
    }

    // Call this when player falls
    public void PlayerFell()
    {
        StartCoroutine(RespawnSequence());
    }

    IEnumerator RespawnSequence()
    {
        // Deal 1 damage
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(1);
        }

        // Wait before respawn
        yield return new WaitForSeconds(respawnDelay);

        // Check if player still has health
        if (playerHealth != null && playerHealth.currentHealth <= 0)
        {
            // Show death panel
            GameUIManager uiManager = FindObjectOfType<GameUIManager>();
            if (uiManager != null)
            {
                uiManager.ShowDeathPanel();
            }
            Time.timeScale = 0f;
            yield break;
        }

        // Respawn player at respawn point
        playerMovement.transform.position = respawnPoint.position;
    }
}