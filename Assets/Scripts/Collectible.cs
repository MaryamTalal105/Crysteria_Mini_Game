using UnityEngine;

public class Collectible : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // play crystal sound
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.collectCrystal);
            }

            // increase score
            GameManager.instance.AddScore();

            // destroy crystal
            Destroy(gameObject);
        }
    }
}