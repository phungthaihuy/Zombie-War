using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] EnemyAI enemy;
    [SerializeField] int enemyCount = 3;

    public List<EnemyAI> enemies = new();
    private float waveDelay = 10f;
    private float enemySpawnRange = 20f;
    private float speed = 3.4f;
    private int enemyHealth = 200;
    private Vector3 center;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        Instance = this;

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        var filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        while (Player.Instance != null)
        {
            SpawnWave(filter);

            //yield return new WaitUntil(() => enemies.Count == 0);
            yield return new WaitForSeconds(waveDelay);
        }
        //SpawnWave(filter);
    }
    void SpawnWave(NavMeshQueryFilter filter)
    {
        center = Player.Instance.transform.position;

        for (int i = 0; i < enemyCount; i++)
        {
            if (TryGetSpawnPoint(filter, out Vector3 pos))
            {
                EnemyAI enemy1 = Instantiate(enemy, pos, Quaternion.identity);
                NavMeshAgent agent = enemy1.gameObject.GetComponent<NavMeshAgent>();
                agent.speed = speed;
                enemy1.gameObject.GetComponent<EnemyHealth>().health = enemyHealth;

                enemies.Add(enemy1);
            }
            else
                Debug.LogWarning("not find spawning point", this);
        }
        speed += .2f;
        enemyCount++;
        enemyHealth += 20;
    }
    bool TryGetSpawnPoint(NavMeshQueryFilter filter, out Vector3 result)
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector2 circle = Random.insideUnitCircle * enemySpawnRange;
            Vector3 point = center + new Vector3(circle.x, 0f, circle.y);

            if (!NavMesh.SamplePosition(point, out NavMeshHit hit, 5f, filter))
                continue;

            Vector3 offset = hit.position - center;
            offset.y = 0f;
            if (offset.sqrMagnitude > enemySpawnRange * enemySpawnRange)
                continue;

            result = hit.position;
            return true;
        }

        result = default;
        return false;
    }
    void Update()
    {
        enemies.RemoveAll(e => e == null);
    }
}
