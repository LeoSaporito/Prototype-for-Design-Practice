using UnityEngine;

public class RoomSelectData : MonoBehaviour
{
    public GameObject room;
    public GameObject gridPosition;
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
        {
            room = null;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
        {
            room = collision.gameObject;
        }

        if (collision.gameObject.CompareTag("Empty"))
        {
            gridPosition = collision.gameObject;
        }
    }
}
