
using UnityEngine;

public enum EnemyType
{
    Broccoli,
    Carrot,
    Corn,
}

public class EnemyFactory : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private EnemyBase broccoliPrefab;
    [SerializeField] private EnemyBase carrotPrefab;
    [SerializeField] private EnemyBase cornPrefab;

    public EnemyBase CreateEnemy(EnemyType enemyType, Vector3 position)
    {
        EnemyBase prefab = null;

        switch (enemyType)
        {
            case EnemyType.Broccoli:
                prefab = broccoliPrefab;
                break;

            case EnemyType.Carrot:
                prefab = carrotPrefab;
                break;

            case EnemyType.Corn:
                prefab = cornPrefab;
                break;
        }

        if (prefab == null)
        {
            Debug.LogError("Enemy prefab is missing!");
            return null;
        }

        return Instantiate(prefab, position, Quaternion.Euler(0, 0, 0));
    }
}
