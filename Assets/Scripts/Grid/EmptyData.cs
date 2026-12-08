using UnityEngine;

public class EmptyData : MonoBehaviour
{
    public int xPosition;
    public int yPosition;
    public GameObject roomObj;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
        {
            roomObj = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
        {
            roomObj = null;
        }
    }
}
