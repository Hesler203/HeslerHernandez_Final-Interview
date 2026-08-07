using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject turret;
    public List<GameObject> CurrentEnemies = new List<GameObject>();

    [SerializeField] private GameObject enemyPrefab;

    [SerializeField] private float spawnDistance = 15f;
    [SerializeField] private float spawnDelay = 0f;
    [SerializeField] private float spawnRate = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), spawnDelay, spawnRate);
    }

    private void SpawnEnemy()
    {
        Vector2 spawnPerimeter = Random.onUnitCircle * spawnDistance;
        Vector3 spawnLocation = new Vector3(spawnPerimeter.x, 0, spawnPerimeter.y);

        GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnLocation, enemyPrefab.transform.rotation);

        float randomSpeed = Random.value * spawnedEnemy.GetComponent<EnemyMovement>().speedMultiplier;
        spawnedEnemy.GetComponent<NavMeshAgent>().speed = randomSpeed;
        spawnedEnemy.GetComponent<NavMeshAgent>().SetDestination(turret.transform.position);
        spawnedEnemy.GetComponent<EnemyMovement>().SetSpawnerRef(this);

        CurrentEnemies.Add(spawnedEnemy);
    }
}


