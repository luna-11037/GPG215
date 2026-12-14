
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBase : MonoBehaviour, IHealth
{
    [SerializeField] protected float health = 100f;
    [SerializeField] protected HealthBarUI healthBar;
    [SerializeField] protected TMP_Text winText;
    [SerializeField] protected Button winButton;

    public bool isDead = false;

    public virtual void HandleHealth(float damage)
    {
        if (isDead)
            return;

        PlayHitAnimation();

        health -= damage;
        healthBar.SetHealthBar(health);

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
        GameManager.Instance.WinGame();
        

        Destroy(gameObject);
    }
}
