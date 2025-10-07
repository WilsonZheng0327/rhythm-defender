using UnityEngine;

public class BorosController : MonoBehaviour
{
    private Animator animator;
    private bool isDead = false;

    private void Awake()
    {
        animator = GetComponent<Animator>(); 
    }

    public void PlayDeathAnimation()
    {
        if (animator != null && !isDead)
        {
            animator.SetTrigger("Die");
            isDead = true;
            Invoke(nameof(DisappearAfterDeath), 1.5f); // ⏳ 1.5 seconds after animation plays
        }
        else
        {
            Debug.LogWarning("[BorosController] Animator not found or already dead.");
        }
    }

    private void DisappearAfterDeath()
    {
        // You can choose: disable or destroy
        gameObject.SetActive(false);
        // or Destroy(gameObject);
    }
}
