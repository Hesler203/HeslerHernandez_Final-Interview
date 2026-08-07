using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private GameObject turret;
    [field: SerializeField]
    public float speedMultiplier { get; private set; }
    private NavMeshAgent navAgent;
    private EnemySpawner enemySpawner;

    void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Turret"))
        {
            Destroy(gameObject);
        }
    }

    public void SetSpawnerRef(EnemySpawner spawnerRef)
    {
        enemySpawner = spawnerRef;
    }

    void OnDestroy()
    {
        enemySpawner.CurrentEnemies.Remove(gameObject);
    }
}
