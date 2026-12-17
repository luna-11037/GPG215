
using System.Collections;
using UnityEngine;

public class EnemyCarrot : EnemyBase
{
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D groundAttack;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float prepareTime = 1f;
    [SerializeField] private float cooldown = 2f;
    [SerializeField] private float damage = 20f;

    private void Start()
    {
        groundAttack.enabled = false;

        GameObject player = GameObject.FindWithTag("Player");
        playerHealth = player.GetComponent<PlayerHealth>();

        StartCoroutine(CarrotAttack());
    }

    private IEnumerator CarrotAttack()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(cooldown);

            animator.Play("CarrotFlop");

            yield return new WaitForSeconds(prepareTime);

            groundAttack.enabled = true;

            yield return new WaitForSeconds(0.5f);

            groundAttack.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth.HandleHealth(damage);
        }
    }
}
