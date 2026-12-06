using UnityEngine;

public class RoomData : MonoBehaviour
{
    public GameObject currentGridSpace;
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
}
