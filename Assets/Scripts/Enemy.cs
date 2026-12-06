using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyType 
    { 
        Basic, ZigZag, Chaser 
    }

    [Header("Datos Generales Enemy")]
    [SerializeField] private EnemyType enemyType = EnemyType.Basic;
    [SerializeField] private float speed = 4f;
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private float lifeTime = 12f;
    [SerializeField] private GameObject explosionPrefab;


    [Header("Enemy ZigZag")]
    [SerializeField] private float zigZagFrequency = 4f;
    [SerializeField] private float zigZagAmplitude = 3f;

    [Header("Shot Enemy")]
    [SerializeField] private bool canShoot = false;
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private float fireRate = 2f;

    [Header("Drops")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    [SerializeField, Range(0f, 1f)] private float dropChance = 0.3f;

    private int currentHealth;
    private float nextFireTime;
    private float spawnTime;
    private Transform playerTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        spawnTime = Time.time;
        nextFireTime = Time.time + Random.Range(0.5f, fireRate);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    private void Update()
    {
        Move();

        if (canShoot && enemyBulletPrefab != null && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
        }
    }

    private void Move()
    {
        switch (enemyType)
        {
            case EnemyType.Basic:
                transform.position += Vector3.down * speed * Time.deltaTime;
                break;

            case EnemyType.ZigZag:
                float xOffset = Mathf.Sin((Time.time - spawnTime) * zigZagFrequency) * zigZagAmplitude;
                Vector3 zigZagDir = new Vector3(xOffset, -speed, 0f);
                transform.position += zigZagDir * Time.deltaTime;
                break;

            case EnemyType.Chaser:
                if (playerTransform != null)
                {
                    Vector3 dir = (playerTransform.position - transform.position).normalized;
                    transform.position += dir * speed * Time.deltaTime;
                }
                else
                {
                    transform.position += Vector3.down * speed * Time.deltaTime;
                }
                break;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }
        TryDropPowerUp();

        if (explosionPrefab != null) Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        AudioManager.Instance?.PlayExplosion();
        Sacudon.Instance?.Shake(0.08f, 0.04f); // En BossFinal ponle (0.5f, 0.5f)
        Destroy(gameObject);

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
    }

    private void TryDropPowerUp()
    {
        if (powerUpPrefabs == null || powerUpPrefabs.Length == 0) return;

        if (Random.value <= dropChance)
        {
            GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
            Instantiate(prefab, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Destroy(collision.gameObject);
            TakeDamage(1);
        }
    }
}