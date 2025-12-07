using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AIController : MonoBehaviour
{
    public float updateRate = 0.1f; // How often to update the destination
    public float fadeDuration = 2.0f; // Duration for the enemy to fade out
    private NavMeshAgent navMeshAgent;
    private Transform playerTransform;
    private Animator animator;
    private bool isDead = false;
    private Renderer enemyRenderer; // Reference to the Renderer for fading
    private Collider enemyCollider; // Reference to the Collider to disable

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>(); // Get the Animator component
        enemyRenderer = GetComponent<Renderer>(); // Get the Renderer component
        enemyCollider = GetComponent<Collider>(); // Get the Collider component

        // Start the coroutine to update the destination
        StartCoroutine(UpdateDestination());
    }

    private IEnumerator UpdateDestination()
    {
        while (!isDead) // Continue until the enemy is dead
        {
            if (playerTransform != null)
            {
                // Set the destination to the player's position
                navMeshAgent.SetDestination(playerTransform.position);
            }

            // Wait for the specified update rate before the next update
            yield return new WaitForSeconds(updateRate);
        }
    }

    // Call this method when the enemy is hit by a bullet
    public void Die()
    {
        if (isDead) return; // Prevent multiple calls

        isDead = true;
        navMeshAgent.isStopped = true; // Stop the enemy's movement
        animator.SetBool("Dead", true); // Trigger the death animation
        enemyCollider.enabled = false; // Disable the collider
        //StartCoroutine(FadeAndDestroy()); // Start the fade out coroutine
    }

/*    private IEnumerator FadeAndDestroy()
    {
        Color startColor = enemyRenderer.material.color;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, 0); // Target color with alpha = 0

        float elapsedTime = 0;

        while (elapsedTime < fadeDuration)
        {
            enemyRenderer.material.color = Color.Lerp(startColor, targetColor, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null; // Wait until the next frame
        }

        enemyRenderer.material.color = targetColor; // Ensure the final color is set
        Destroy(gameObject); // Destroy the enemy game object
    }*/
}