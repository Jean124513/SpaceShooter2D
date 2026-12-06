using System;
using UnityEngine;

public class BossFinal : MonoBehaviour
{
    public static event Action OnBossDefeated;

    [Header("Estadisticas")]
    [SerializeField] private int maxHealth = 25;
    [SerializeField] private int scoreValue = 1000;

    [Header("Movimiento")]
    [SerializeField] private float entrySpeed = 3f;
    [SerializeField] private float targetY = 3.2f;
    [SerializeField] private float patrolSpeed = 3.5f;
    [SerializeField] private float patrolLimitX = 6f;
    [SerializeField] private GameObject explosionPrefab;

    [Header("Ataque Boss")]
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private float fireRate = 1.8f;
    [SerializeField] private int bulletsPerSpread = 5;
    [SerializeField] private float spreadAngle = 60f;

    private int currentHealth;
    private bool inPosition;
    private int patrolDirection = 1;
    private float nextFireTime;

    private void Start()
    {
        currentHealth = maxHealth;
        nextFireTime = Time.time + 1f;
    }

    private void Update()
    {
        if (!inPosition)
        {
            transform.position += Vector3.down * entrySpeed * Time.deltaTime;
            if (transform.position.y <= targetY)
            {
                inPosition = true;
            }
            return;
        }

        // Patrulla horizontal
        transform.position += Vector3.right * patrolDirection * patrolSpeed * Time.deltaTime;
        if (transform.position.x >= patrolLimitX) patrolDirection = -1;
        else if (transform.position.x <= -patrolLimitX) patrolDirection = 1;

        // Disparo en abanico
        if (enemyBulletPrefab != null && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            FireSpread();
        }
    }

    private void FireSpread()
    {
        float startAngle = -spreadAngle / 2f;
        float angleStep = bulletsPerSpread > 1 ? spreadAngle / (bulletsPerSpread - 1) : 0f;

        for (int i = 0; i < bulletsPerSpread; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            Vector2 dir = Quaternion.Euler(0f, 0f, currentAngle) * Vector2.down;

            GameObject bulletObj = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
            if (bulletObj.TryGetComponent(out EnemyShot bullet))
            {
                bullet.SetDirection(dir);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.transform.localScale = Vector3.one * 2.5f;
        }

        AudioManager.Instance?.PlayExplosion();
        Sacudon.Instance?.Shake(0.5f, 0.5f);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }

        OnBossDefeated?.Invoke();
        Destroy(gameObject);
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