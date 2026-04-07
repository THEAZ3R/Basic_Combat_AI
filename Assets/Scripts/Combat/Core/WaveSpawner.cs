using UnityEngine;
using System.Collections;
public class WaveSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int enemiesPerWave = 3;
    public float timeBetweenWaves = 5f;
    private int currentWave = 0;
    private int enemiesAlive = 0;
    void Start() => StartCoroutine(SpawnWaves());
    IEnumerator SpawnWaves()
    {
        while (true)
        {
            currentWave++;
            Debug.Log($"Wave {currentWave} starting!");
            int count = enemiesPerWave + (currentWave - 1);
            for (int i = 0; i < count; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitUntil(() => enemiesAlive == 0);
            Debug.Log($"Wave {currentWave} complete!");
            yield return new WaitForSeconds(timeBetweenWaves);

        }
    }
    private void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;
        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(enemyPrefab, sp.position, sp.rotation);
        Health h = enemy.GetComponent<Health>();
        if (h != null) h.OnDeath.AddListener(() => enemiesAlive--);
        enemiesAlive++;
    }
}