
using System.Collections.Generic;
using UnityEngine;

public class CornPool : MonoBehaviour
{
    [SerializeField] private EnemyCornBomb bombPrefab;
    [SerializeField] private int poolSize = 5;

    private List<EnemyCornBomb> bombs = new List<EnemyCornBomb>();

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            EnemyCornBomb bomb = Instantiate(bombPrefab, transform);
            bomb.gameObject.SetActive(false);

            bombs.Add(bomb);
        }
    }

    public void SpawnBomb(Vector3 position, Vector3 target)
    {
        foreach (EnemyCornBomb bomb in bombs)
        {
            if (!bomb.gameObject.activeInHierarchy)
            {
                bomb.transform.position = position;
                bomb.gameObject.SetActive(true);
                bomb.Launch(target);
                return;
            }
        }

        Debug.Log("No available Corn Bombs!");
    }
}
