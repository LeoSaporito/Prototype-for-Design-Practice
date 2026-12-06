using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public List<GameObject> leftRooms = new List<GameObject>();
    public List<GameObject> rightRooms = new List<GameObject>();
    public List<GameObject> gridSpaces = new List<GameObject>();

    public GameObject[,] roomPositions;

    public int xRoom;
    public int yRoom;

    private void Start()
    {
        roomPositions = new GameObject[xRoom, yRoom];

        SetRoomsArray();
    }
    public void SetRoomsArray()
    {
        foreach (GameObject gridSpace in gridSpaces)
        {
            RaycastHit2D hit = Physics2D.Raycast(gridSpace.transform.position, Vector2.zero);

            if (hit.collider != null)
            {
                //print(hit.collider.name);

                SetRoomPosition(hit.collider.gameObject, gridSpace);
            }
            else
            {
                SetEmptyPosition(gridSpace);
            }
        }
    }
    public void SetRoomPosition(GameObject roomObj, GameObject gridSpace)
    {
        RoomData roomData = roomObj.GetComponent<RoomData>();
        EmptyData emptyData = gridSpace.GetComponent<EmptyData>();
        roomData.currentGridSpace = gridSpace;

        roomData.SetXPosition(emptyData.xPosition);
        roomData.SetYPosition(emptyData.yPosition);

        roomPositions[roomData.xPosition, roomData.yPosition] = roomObj;

        print("Room: [" + roomData.xPosition + ", " + roomData.yPosition + "]");
    }
    public void SetEmptyPosition(GameObject gridSpace)
    {
        EmptyData emptyData = gridSpace.GetComponent<EmptyData>();

        roomPositions[emptyData.xPosition, emptyData.yPosition] = gridSpace;

        print("Empty: [" + emptyData.xPosition + ", " + emptyData.yPosition + "]");
    }
    public void EmptyRoomPosition(int x, int y, GameObject roomObj)
    {
        RoomData roomData = roomObj.GetComponent<RoomData>();

        roomPositions[x, y] = roomData.currentGridSpace;
    }
    public GameObject GetGridSpacePosition(int x, int y)
    {
        return roomPositions[x, y];
    }
}
