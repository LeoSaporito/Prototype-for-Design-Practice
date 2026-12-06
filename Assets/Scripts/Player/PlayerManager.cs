using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerManager : MonoBehaviour
{
    [Header ("Player Data")]
    public string playerName;
    public GameObject currentRoom;
    
    [Header ("References")]
    public InputManager inputManager;
    public PlayerMovement playerMovement;
    public RoomManager roomManager;

    [Header("Player State")]
    public bool canMoveRoom;
    void Start()
    {
        inputManager = GetComponent<InputManager>();
        playerMovement = GetComponent<PlayerMovement>();
        roomManager = FindFirstObjectByType<RoomManager>();

        canMoveRoom = true;
    }

    void Update()
    {
        MoveRoomInput();
    }
    private void FixedUpdate()
    {
        playerMovement.MovePlayer(inputManager.movePlayerInput);
    }
    private void MoveRoomInput()
    {
        if (canMoveRoom)
        {
            //Move room up
            if (inputManager.moveRoomInput.y >= 0.75f)
            {
                MoveRoom(0, 1);

                canMoveRoom = false;
            }
            //Move room down
            else if (inputManager.moveRoomInput.y <= -0.75f)
            {
                MoveRoom(0, -1);
            
                canMoveRoom = false;
            }
            //Move room left
            else if (inputManager.moveRoomInput.x <= -0.75f)
            {
                MoveRoom(-1, 0);
            
                canMoveRoom = false;
            }
            //Move room right
            else if (inputManager.moveRoomInput.x >= 0.75f)
            {
                MoveRoom(1, 0);

                canMoveRoom = false;
            }       
        }

        //Reset canMoveRoom
        if (inputManager.moveRoomInput.y < 0.75f && inputManager.moveRoomInput.y > -0.75f &&
            inputManager.moveRoomInput.x < 0.75f && inputManager.moveRoomInput.x > -0.75f)
        {
            canMoveRoom = true;
        }
    }
    private void MoveRoom(int x, int y)
    {
        RoomData roomData = currentRoom.GetComponent<RoomData>();
        GameObject gridSpace = roomManager.GetGridSpacePosition(roomData.xPosition + x, roomData.yPosition + y);

        if (gridSpace.CompareTag("Room"))
        {
            return;
        }
        else
        {
            roomManager.EmptyRoomPosition(roomData.xPosition, roomData.yPosition, roomData.gameObject);
            roomManager.SetRoomPosition(currentRoom, gridSpace);
            roomData.MoveRoom(gridSpace.transform);
        }
    }
}
