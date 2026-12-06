using UnityEngine;

public class Layer : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 1.5f;
    [SerializeField] private float spriteHeight = 10f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position += Vector3.down * scrollSpeed * Time.deltaTime;

        if (transform.position.y <= startPos.y - spriteHeight)
        {
            transform.position = startPos;
        }
    }
}
