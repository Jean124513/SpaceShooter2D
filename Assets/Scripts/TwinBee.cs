using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TwinBee : MonoBehaviour
{
    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;
    [SerializeField] InputActionReference reloadAction;

    [Header("Movimiento y Recompensas")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float screenPadding = 0.5f;
    [SerializeField] private GameObject explosionPrefab;

    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;
    [SerializeField] private float fireRate = 0.2f;

    [Header("Combate")]
    [SerializeField] private float invulnerabilityDuration = 2f;
    [SerializeField] private int maxAmmo = 10;
    [SerializeField] private float reloadTime = 1.5f;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private int bombBossDamage = 25;
    [SerializeField] private float bombCooldown = 0.25f;

    private int currentAmmo;
    private bool isReloading = false;
    private Vector2 rawMovement;
    private bool isShooting;
    private float nextFireTime;
    private bool isInvulnerable;
    private bool isTripleShotActive;
    private bool hasShield;
    private Coroutine tripleShotCoroutine;
    private float lastBombTime = -10f;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();
        reloadAction.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShotStarted;
        shot.action.canceled += OnShotCanceled;
    }

    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShotStarted;
        shot.action.canceled -= OnShotCanceled;

        reloadAction.action.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    // Update is called once per frame
    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (isShooting && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Fire();
        }

        if (bomb != null && bomb.action != null && bomb.action.WasPressedThisFrame())
        {
            if (Time.time - lastBombTime >= bombCooldown)
            {
                lastBombTime = Time.time;
                ActivateBomb();
            }
        }

        if (reloadAction != null && reloadAction.action != null && reloadAction.action.WasPressedThisFrame() && !isReloading && currentAmmo < maxAmmo)
        {
            StartCoroutine(ReloadRoutine());
        }
    }
    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        Vector3 newPosition = transform.position + (Vector3)(rawMovement * moveSpeed) * Time.fixedDeltaTime;
        transform.position = ClampToScreen(newPosition);
    }

    private Vector3 ClampToScreen(Vector3 targetPosition)
    {
        if (mainCamera == null) return targetPosition;

        Vector3 minBounds = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 maxBounds = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        targetPosition.x = Mathf.Clamp(targetPosition.x, minBounds.x + screenPadding, maxBounds.x - screenPadding);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minBounds.y + screenPadding, maxBounds.y - screenPadding);

        return targetPosition;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShotStarted(InputAction.CallbackContext ctx)
    {
        isShooting = true;
    }

    private void OnShotCanceled(InputAction.CallbackContext ctx)
    {
        isShooting = false;
    }

    private void ActivateBomb()
    {
        if (GameManager.Instance == null || !GameManager.Instance.TryUseBomb()) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            GameManager.Instance.AddScore(100);
            Destroy(enemy);
        }

        GameObject[] enemyBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        foreach (GameObject bullet in enemyBullets)
        {
            Destroy(bullet);
        }

        BossFinal boss = FindAnyObjectByType<BossFinal>();
        if (boss != null)
        {
            boss.TakeDamage(bombBossDamage);
        }

        Debug.Log("¡BOMBA ACTIVADA!");
        AudioManager.Instance?.PlayBomb();
        Sacudon.Instance?.Shake(0.4f, 0.45f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isInvulnerable) return;

        if (collision.CompareTag("Enemy") || collision.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject);
            TakeDamage();
        }
    }

    public void OnReload()
    {
        if (!isReloading && currentAmmo < maxAmmo)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    private void TakeDamage()
    {
        if (GameManager.Instance == null) return;

        if (hasShield)
        {
            hasShield = false;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
            }
            StartCoroutine(InvulnerabilityCoroutine());
            return;
        }

        GameManager.Instance.LoseLife();

        if (GameManager.Instance.IsGameOver)
        {
            gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
        AudioManager.Instance?.PlayPlayerHit();
        Sacudon.Instance?.Shake(0.25f, 0.3f);

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.transform.localScale = Vector3.one * 0.7f;
        }
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        while (elapsed < invulnerabilityDuration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
        isInvulnerable = false;
    }

    private void Fire()
    {
        if (isReloading) return;

        AudioManager.Instance?.PlayShoot();

        if (isTripleShotActive)
        {
            Vector3 offset = new Vector3(0.45f, 0f, 0f);
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            Instantiate(shotPrefab, shotPosition.position - offset, Quaternion.identity);
            Instantiate(shotPrefab, shotPosition.position + offset, Quaternion.identity);
        }
        else
        {
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }

        currentAmmo--;
        UpdateAmmoUI();

        if (currentAmmo <= 0)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    public void ActivateTripleShot(float duration)
    {
        if (tripleShotCoroutine != null)
        {
            StopCoroutine(tripleShotCoroutine);
        }
        tripleShotCoroutine = StartCoroutine(TripleShotRoutine(duration));
    }

    private IEnumerator TripleShotRoutine(float duration)
    {
        isTripleShotActive = true;
        yield return new WaitForSeconds(duration);
        isTripleShotActive = false;
        tripleShotCoroutine = null;
    }

    public void ActivateShield()
    {
        hasShield = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.cyan;
        }
    }

    public void UpgradeSpeed(float bonus)
    {
        moveSpeed += bonus;
    }

    public void UpgradeFireRate(float reduction)
    {
        fireRate = Mathf.Max(0.06f, fireRate - reduction);
    }
    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        AudioManager.Instance?.PlayReload();
        if (ammoText != null) ammoText.text = "RECARGANDO...";

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = $"BALAS: {currentAmmo}/{maxAmmo}";
        }
    }
}
