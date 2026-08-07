using System.Collections.Generic;
using UnityEngine;

public class TargetClosestEnemy : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private float enemyDetectionRange = 5f;

    void Update()
    {
        FindClosestEnemy(enemySpawner.CurrentEnemies);
    }

    private GameObject FindClosestEnemy(List<GameObject> currentEnemies)
    {
        GameObject closestEnemy = null;
        float distanceToLastEnemy = enemyDetectionRange;

        foreach (GameObject enemy in currentEnemies)
        {
            float enemyDistance = Vector3.Distance(transform.position, enemy.transform.position);

            if (enemyDistance < enemyDetectionRange && enemyDistance < distanceToLastEnemy)
            {
                closestEnemy = enemy;
                distanceToLastEnemy = enemyDistance;
            }
        }

        return closestEnemy;
    }
}
