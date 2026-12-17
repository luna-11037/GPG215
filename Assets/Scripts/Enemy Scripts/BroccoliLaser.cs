
using System.Collections;
using UnityEngine;

public class BroccoliLaser : MonoBehaviour
{
    [Header("References")]
    //[SerializeField] private GameObject player;

    [SerializeField] private Transform playerPosition;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] private Transform laserOrigin;
    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private LayerMask playerLayer;

    [SerializeField] private BrocaliAnimationCaller animation;

    [Header("Timing")]
    [SerializeField] private float chargeTime = 1f;
    [SerializeField] private float activeTime = 2f;
    [SerializeField] private float cooldownTime = 2f;

    [Header("Beam")]
    [SerializeField] private float beamLength = 20f;
    [SerializeField] private float turnSpeed = 90f;
    private Vector2 laserDirection;
    [SerializeField] private float laserDamage = 2f;

    private float currentAngle;
    private bool isAttacking;

    private bool isDead;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip takingDamage;

    private void Start()
    {
        isDead = false;
        laserLine.enabled = false;

        currentAngle = -90f;
        StartCoroutine(LaserLoop());

        GameObject player = GameObject.FindWithTag("Player");
        playerPosition = player.transform;
        playerHealth = player.GetComponent<PlayerHealth>();
    }

    private IEnumerator LaserLoop()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(chargeTime);

            laserLine.enabled = true;
            isAttacking = true;

            yield return new WaitForSeconds(activeTime);

            isAttacking = false;
            laserLine.enabled = false;

            yield return new WaitForSeconds(cooldownTime);
        }
    }

    private void Update()
    {
        if (!isAttacking || playerPosition == null ||
            laserOrigin == null || laserLine == null)
            return;

        FindPlayer();

        EnemyBase enemy = gameObject.GetComponent<EnemyBase>();
        if (enemy.isDead)
        {
            isDead = true;
        }

        if (!isDead)
        {
            HandleLaser();
        }
    }

    private void FindPlayer()
    {
        Vector2 followPlayer =
            (Vector2)playerPosition.position -
            (Vector2)laserOrigin.position;

        float targetAngle =
            Mathf.Atan2(followPlayer.y, followPlayer.x) * Mathf.Rad2Deg;

        currentAngle = Mathf.MoveTowardsAngle(
            currentAngle,
            targetAngle,
            turnSpeed * Time.deltaTime
        );

        laserDirection = new Vector2(
            Mathf.Cos(currentAngle * Mathf.Deg2Rad),
            Mathf.Sin(currentAngle * Mathf.Deg2Rad)
        );
    }

    private void HandleLaser()
    {
        animation.PlayAttackAnimation();

        RaycastHit2D hit = Physics2D.Raycast(
            laserOrigin.position,
            laserDirection,
            beamLength,
            playerLayer
        );

        Vector2 endPosition;

        if (hit.collider != null)
        {
            endPosition = hit.point;

            Debug.DrawLine(
                laserOrigin.position,
                hit.point
            );

            DamagePlayer();
        }
        else
        {
            endPosition =
                (Vector2)laserOrigin.position +
                laserDirection * beamLength;
        }

        laserLine.SetPosition(0, laserOrigin.position);
        laserLine.SetPosition(1, endPosition);
    }

    private void DamagePlayer()
    {
        playerHealth.HandleHealth(laserDamage);
        audioSource.PlayOneShot(takingDamage);
    }
}
