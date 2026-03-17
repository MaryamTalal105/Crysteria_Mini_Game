using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;

    Transform player;
    bool chasing = false;

    Animator animator;

    public float attackCooldown = 1.5f;
    float lastAttackTime;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (chasing)
        {
            animator.SetBool("IsChasing", true);

            transform.position =
            Vector2.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            chasing = true;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time > lastAttackTime + attackCooldown)
            {
                Health playerHealth =
                collision.gameObject.GetComponent<Health>();

                playerHealth.TakeDamage(1);

                lastAttackTime = Time.time;
            }
        }
    }
}