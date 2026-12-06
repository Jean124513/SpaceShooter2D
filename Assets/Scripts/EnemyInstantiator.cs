using System.Collections;
using UnityEngine;

public class EnemyInstatiator : MonoBehaviour
{
    [Header("Area de Spawn")]
    [SerializeField] private Transform topleft;
    [SerializeField] private Transform bottomRight;

    [Header("Enemy y Boss")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int scorePerBoss = 1000;

    private bool isBossActive;
    private int nextBossScore;

    private void OnEnable()
    {
        BossFinal.OnBossDefeated += HandleBossDefeated;
    }

    private void OnDisable()
    {
        BossFinal.OnBossDefeated -= HandleBossDefeated;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        nextBossScore = scorePerBoss;
        StartCoroutine(InstantiateCoroutine());
    }

    private IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) continue;
            if (isBossActive) continue;

            if (bossPrefab != null && GameManager.Instance != null && GameManager.Instance.Score >= nextBossScore)
            {
                SpawnBoss();
                continue;
            }

            SpawnRandomEnemy();
        }
    }

    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        float randX = Random.Range(topleft.position.x, bottomRight.position.x);
        float randY = Random.Range(topleft.position.y, bottomRight.position.y);
        Vector3 pos = new Vector3(randX, randY, 0f);

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private void SpawnBoss()
    {
        isBossActive = true;
        Vector3 bossPos = new Vector3(0f, topleft.position.y + 1.5f, 0f);
        Instantiate(bossPrefab, bossPos, Quaternion.identity);
        Debug.Log("¡JEFE EN CAMINO!");
    }

    private void HandleBossDefeated()
    {
        isBossActive = false;
        nextBossScore += scorePerBoss;
        Debug.Log("¡JEFE DERROTADO!");
    }
}
