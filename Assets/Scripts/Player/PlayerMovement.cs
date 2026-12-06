using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float moveSpeed = 5f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void MovePlayer(Vector2 directionalInput)
    {
        rb.linearVelocity = new Vector2(
            directionalInput.x * moveSpeed * Time.fixedDeltaTime,
            directionalInput.y * moveSpeed * Time.fixedDeltaTime);
    }
    public void MoveRoom(Transform gridSpaceTransform)
    {
        transform.position = gridSpaceTransform.transform.position;
    }
}
