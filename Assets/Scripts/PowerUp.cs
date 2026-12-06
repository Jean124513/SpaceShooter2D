using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { TripleShot, Shield, ExtraLife, ExtraBomb }

    [SerializeField] private PowerUpType powerUpType = PowerUpType.TripleShot;
    [SerializeField] private float fallSpeed = 2.5f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private float tripleShotDuration = 7f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        switch (powerUpType)
        {
            case PowerUpType.TripleShot:
                if (collision.TryGetComponent(out TwinBee playerTriple))
                {
                    playerTriple.ActivateTripleShot(tripleShotDuration);
                }
                break;

            case PowerUpType.Shield:
                if (collision.TryGetComponent(out TwinBee playerShield))
                {
                    playerShield.ActivateShield();
                }
                break;

            case PowerUpType.ExtraLife:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddLife();
                }
                break;

            case PowerUpType.ExtraBomb:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddBomb();
                }
                break;
        }

        Debug.Log($"Power-Up recogido: {powerUpType}");
        AudioManager.Instance?.PlayPowerUp();
        Destroy(gameObject);
    }
}
