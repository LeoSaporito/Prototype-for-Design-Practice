using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public List<GameObject> leftRooms = new List<GameObject>();
    public List<GameObject> rightRooms = new List<GameObject>();
    public List<GameObject> gridSpaces = new List<GameObject>();

    public GameObject midpoint;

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

            if (hit.collider != null && hit.collider.gameObject.CompareTag("Room"))
            {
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

        emptyData.roomObj = roomObj;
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
        EmptyData emptyData = roomData.currentGridSpace.GetComponent<EmptyData>();

        emptyData.roomObj = null;
        roomPositions[x, y] = roomData.currentGridSpace;
    }
    public GameObject GetGridSpacePosition(int x, int y)
    {
        return roomPositions[x, y];
    }
    public bool PositionOnLevel(int x, int y)
    {
        if (x < 0 || y < 0 || x >= roomPositions.GetLength(0) || y >= roomPositions.GetLength(1))
        {
            return false;
        }

        return true;
    }
    public void RoomPassesMidpoint(GameObject roomObj)
    {
        foreach (GameObject room in rightRooms)
        {
            if (roomObj == room)
            { 
                if (roomObj.transform.position.x < midpoint.transform.position.x)
                {
                    leftRooms.Add(roomObj);
                    rightRooms.Remove(roomObj);

                    return;
                }
            }
        }

        foreach (GameObject room in leftRooms)
        {
            if (roomObj == room)
            { 
                if (roomObj.transform.position.x > midpoint.transform.position.x)
                {
                    rightRooms.Add(roomObj);
                    leftRooms.Remove(roomObj);

                    return;
                }
            }
        }
    }
}
