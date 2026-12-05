using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public List<GameObject> leftRooms = new List<GameObject>();
    public List<GameObject> rightRooms = new List<GameObject>();

    public GameObject[,] rooms;

    public int xRoom;
    public int yRoom;

    private void Start()
    {
        rooms = new GameObject[xRoom, yRoom];
    }
}
