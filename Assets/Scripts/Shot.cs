using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] private GameObject hitEffectPrefab;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifeTime = 5f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;

        // Convierte la posición a coordenadas de pantalla (0 a 1)
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewPos.y > 1.02f || viewPos.y < -0.02f || viewPos.x < -0.02f || viewPos.x > 1.02f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Enemy>() != null || other.GetComponent<BossFinal>() != null)
        {
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }
        }
    }
}