
using TMPro;
using UnityEngine;

public class EnemyBase : MonoBehaviour, IHealth
{
    [SerializeField] protected float health = 100f;
    [SerializeField] protected HealthBarUI healthBar;
    [SerializeField] protected TMP_Text winText;

    protected bool isDead = false;

    public virtual void HandleHealth(float damage)
    {
        if (isDead)
            return;

        PlayHitAnimation();

        health -= damage;
        healthBar.SetHealthBar(health);

        Debug.Log("Enemy hit! Health: " + health);

        if (health <= 0)
        {
            HandleDeath();
        }
    }

    protected virtual void PlayHitAnimation()
    {

    }

    protected virtual void HandleDeath()
    {
        isDead = true;

        winText.text = "You win!";
        GameManager.Instance.EndGame();

        Destroy(gameObject);
    }
}
