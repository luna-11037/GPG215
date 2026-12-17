using UnityEngine;

public class Respawn : MonoBehaviour
{
    [SerializeField] private Transform respawnPosition;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Entered by: " + other.name + " tag: " + other.tag);
            other.transform.position = respawnPosition.position;
        }
    }
}


