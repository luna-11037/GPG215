
using System.Collections;
using UnityEngine;

public class EnemyCorn : EnemyBase
{
    [Header("References")]
    [SerializeField] private Transform bombSpawnPoint;
    [SerializeField] private CornPool cornPool;
    [SerializeField] private Transform player;

    [Header("Attack Settings")]
    [SerializeField] private int bombAmount = 5;
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private float launchDelay = 0.2f;
    [SerializeField] private float spreadDistance = 2f;

    private void Start()
    {
        if (player == null)
            player = GameObject.FindWithTag("Player").transform;

        StartCoroutine(AttackLoop());
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown);

            for (int i = 0; i < bombAmount; i++)
            {
                Vector3 targetPosition = player.position;

                targetPosition.x += Random.Range(-spreadDistance, spreadDistance);

                cornPool.SpawnBomb(bombSpawnPoint.position, targetPosition);

                yield return new WaitForSeconds(launchDelay);
            }
        }
    }
}
