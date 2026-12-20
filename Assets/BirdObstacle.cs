using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BirdObstacle : MonoBehaviour
{
    [SerializeField] private Sprite wingDown;
    [SerializeField] private Sprite wingUp;
    [SerializeField, Min(1)] private int framesPerSecond = 8;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        int frame = Mathf.FloorToInt(Time.time * framesPerSecond);
        spriteRenderer.sprite = frame % 2 == 0 ? wingDown : wingUp;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player != null)
            player.Die();
    }
}