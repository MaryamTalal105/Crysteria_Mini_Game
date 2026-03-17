using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth;

    public Image healthBar;

    Animator animator;
    bool isDead = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (CompareTag("Enemy"))
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.spiderHit);
        }
        else if (CompareTag("Player"))
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.charHit);
        }

        if (animator != null)
            animator.SetTrigger("Hit");

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.fillAmount = (float)currentHealth / maxHealth;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log(gameObject.name + " died");

        if (animator != null)
            animator.SetTrigger("Die");

        if (CompareTag("Player"))
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.musicSource.Stop();
                AudioManager.instance.PlaySFX(AudioManager.instance.loseSound);
            }
            Invoke("LoadGameOver", 2.2f);
        }
        else
        {
            Destroy(gameObject, 1.2f);
        }
    }
    void LoadGameOver()
    {
        SceneManager.LoadScene("GameOverScene");
    }
}
