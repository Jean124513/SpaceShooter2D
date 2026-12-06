using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private float lifeTime = 5f;

    private Vector2 moveDirection = Vector2.down;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    private void Update()
    {
        transform.position += (Vector3)(moveDirection * speed) * Time.deltaTime;
    }
}