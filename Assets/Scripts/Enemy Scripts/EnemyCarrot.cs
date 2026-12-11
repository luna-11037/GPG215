
using System.Collections;
using UnityEngine;

public class EnemyCarrot : EnemyBase
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D leftAttack;
    [SerializeField] private Collider2D rightAttack;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Attack Settings")]
    [SerializeField] private float prepareTime = 1f;
    [SerializeField] private float cooldown = 2f;
    [SerializeField] private float damage = 20f;

    private bool isAttacking = false;

    private void Start()
    {
        leftAttack.enabled = false;
        rightAttack.enabled = false;

        GameObject player = GameObject.FindWithTag("Player");
        playerHealth = player.GetComponent<PlayerHealth>();

        StartCoroutine(CarrotAttack());
    }

    private IEnumerator CarrotAttack()
    {
        while (true)
        {
            yield return new WaitForSeconds(cooldown);

            int side = Random.Range(0, 2);

            if (side == 0)
            {
                animator.SetTrigger("LeftSlam");
            }
            else
            {
                animator.SetTrigger("RightSlam");
            }

            yield return new WaitForSeconds(prepareTime);

            if (side == 0)
                leftAttack.enabled = true;
            else
                rightAttack.enabled = true;

            yield return new WaitForSeconds(0.5f);

            leftAttack.enabled = false;
            rightAttack.enabled = false;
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
