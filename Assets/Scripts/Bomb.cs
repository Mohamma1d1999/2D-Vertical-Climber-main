using UnityEngine;
using System.Collections;

public class Bomb : MonoBehaviour
{
    public GameObject explosionEffect;
    public float explosionDuration = 0.5f;
    private bool hasExploded = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasExploded)
        {
            hasExploded = true;

            // Deal 1 damage to player (not instant death)
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.TakeDamage(1);
            }

            // Show explosion effect
            Explode();

            // Reset bomb after short delay
            StartCoroutine(ResetBomb());
        }
    }

    void Explode()
    {
        if (explosionEffect != null)
        {
            GameObject explosion = Instantiate(
                explosionEffect, transform.position, Quaternion.identity);
            Destroy(explosion, explosionDuration);
        }

        // Disable collider temporarily
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    IEnumerator ResetBomb()
    {
        // Wait before re-enabling collider
        yield return new WaitForSeconds(2f);

        hasExploded = false;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }
}