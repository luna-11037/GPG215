
using System.Collections.Generic;
using UnityEngine;

public class CornPool : MonoBehaviour
{
    [SerializeField] private CornBomb bombPrefab;
    [SerializeField] private int poolSize = 6;

    private List<CornBomb> bombs = new List<CornBomb>();

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CornBomb bomb = Instantiate(bombPrefab, transform);
            bomb.gameObject.SetActive(false);

            bombs.Add(bomb);
        }
    }

    public void SpawnBomb(Vector3 position, Vector3 target)
    {
        foreach (CornBomb bomb in bombs)
        {
            if (!bomb.gameObject.activeInHierarchy)
            {
                bomb.transform.position = position;
                bomb.gameObject.SetActive(true);
                bomb.Launch(target);
                return;
            }
        }

    }
}
