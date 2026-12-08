using UnityEngine;

public class RoomData : MonoBehaviour
{
    public GameObject currentGridSpace;
    public GameObject player;
    public int xPosition;
    public int yPosition;

    public void MoveRoom(Transform newPosition)
    {
        transform.position = newPosition.position;
    }
    public void SetXPosition(int xNewPosition)
    {
        xPosition = xNewPosition;
    }
    public void SetYPosition(int yNewPosition)
    {
        yPosition = yNewPosition;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.gameObject;
        }

        if (collision.gameObject.CompareTag("Empty"))
        {
            currentGridSpace = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = null;
        }
    }
}
