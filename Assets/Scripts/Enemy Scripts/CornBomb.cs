
using UnityEngine;

public class CornBomb : MonoBehaviour
{
    [SerializeField] private LayerMask playerLayer;

    [SerializeField] private float jumpHeight = 3f;
    [SerializeField] private float jumpSpeed = 3f;
    [SerializeField] private float explosionRadius = 1f;
    [SerializeField] private float damage = 20f;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float timer;
    private float flightTime;
    private bool isFlying;

    public void Launch(Vector3 target)
    {
        startPosition = transform.position;
        targetPosition = target;

        timer = 0f;
        flightTime = Vector3.Distance(startPosition, targetPosition) / jumpSpeed;

        isFlying = true;
    }

    private void Update()
    {
        if (!isFlying)
            return;

        timer += Time.deltaTime;

        float progress = Mathf.Clamp01(timer / flightTime);

        Vector3 position = Vector3.Lerp(startPosition, targetPosition, progress);

        position.y += Mathf.Sin(progress * Mathf.PI) * jumpHeight;

        transform.position = position;

        if (progress >= 1f)
        {
            Explode();
        }
    }

    private void Explode()
    {
        isFlying = false;

        Collider2D hit = Physics2D.OverlapCircle(
            transform.position,
            explosionRadius,
            playerLayer
        );

        if(hit!=null)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>();

            if (health != null)
                health.HandleHealth(damage);
        }

        gameObject.SetActive(false);
    }
}
