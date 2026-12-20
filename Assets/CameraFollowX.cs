using UnityEngine;

public class CameraFollowX : MonoBehaviour
{
    [SerializeField] private Transform player;
    private float offsetX;

    private void Start()
    {
        if (player != null)
            offsetX = transform.position.x - player.position.x;
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 position = transform.position;
        position.x = Mathf.Max(position.x, player.position.x + offsetX);
        transform.position = position;
    }
}