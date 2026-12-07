using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public PlayerManager playerManager;
    public InputManager inputManager;
    private Rigidbody2D rb;

    [Header("Data")]
    public float moveSpeed = 5f;
    public bool canMoveRoom;
    public bool canChangeRoom;
    public bool roomMidpointCheck;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerManager = GetComponent<PlayerManager>();
        inputManager = GetComponent<InputManager>();

        canMoveRoom = true;
        canChangeRoom = true;
    }
    void Update()
    {
        MoveRoomInput();
        ChangeRoomInput();
    }
    private void FixedUpdate()
    {
        MovePlayer(inputManager.movePlayerInput);
    }

    // <<-------------- MOVING THE PLAYER -------------->> //
    public void MovePlayer(Vector2 directionalInput)
    {
        rb.linearVelocity = new Vector2(
            directionalInput.x * moveSpeed * Time.fixedDeltaTime,
            directionalInput.y * moveSpeed * Time.fixedDeltaTime);
    }

    // <<-------------- MOVING THE ROOMS -------------->> //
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

        //Reset after room is move
        if (inputManager.moveRoomInput.y < 0.75f && inputManager.moveRoomInput.y > -0.75f &&
            inputManager.moveRoomInput.x < 0.75f && inputManager.moveRoomInput.x > -0.75f)
        {
            canMoveRoom = true;
            roomMidpointCheck = false;
        }
    }
    private void MoveRoom(int x, int y)
    {
        RoomData roomData = playerManager.roomToMove.GetComponent<RoomData>();

        GameObject gridSpace = playerManager.roomManager.GetGridSpacePosition(roomData.xPosition + x, roomData.yPosition + y);

        if (gridSpace.CompareTag("Room"))
        {
            return;
        }
        else
        {
            playerManager.roomManager.EmptyRoomPosition(roomData.xPosition, roomData.yPosition, roomData.gameObject);
            playerManager.roomManager.SetRoomPosition(playerManager.roomToMove, gridSpace);
            roomData.MoveRoom(gridSpace.transform);

            if (!roomMidpointCheck)
            {
                playerManager.roomManager.RoomPassesMidpoint(playerManager.roomToMove);

                roomMidpointCheck = true;
            }
        }        
    }

    // <<-------------- CHANGING THE ROOMS -------------->> //
    private void ChangeRoomInput()
    {
        if (canChangeRoom)
        {
            //Change room up
            if (Gamepad.current.dpad.up.wasPressedThisFrame)
            {
                ChangeRoom(0, 1);

                canChangeRoom = false;
            }
            //Change room down
            else if (Gamepad.current.dpad.down.wasPressedThisFrame)
            {
                ChangeRoom(0, -1);

                canChangeRoom = false;
            }
            //Change room left
            else if (Gamepad.current.dpad.left.wasPressedThisFrame)
            {
                ChangeRoom(-1, 0);            
                
                canChangeRoom = false;
            }
            //Change room right
            else if (Gamepad.current.dpad.right.wasPressedThisFrame)
            {
                ChangeRoom(1, 0);            
                
                canChangeRoom = false;
            }
        }

        if (Gamepad.current.dpad.up.wasReleasedThisFrame ||
            Gamepad.current.dpad.down.wasReleasedThisFrame ||
            Gamepad.current.dpad.left.wasReleasedThisFrame ||
            Gamepad.current.dpad.right.wasReleasedThisFrame)
        {
            canChangeRoom = true;
        }
    }
    private void ChangeRoom(int x, int y)
    {
        RoomData roomData = playerManager.roomToMove.GetComponent<RoomData>();

        print(roomData.xPosition + x + ", " + (roomData.yPosition + y));
        EmptyData emptyData = playerManager.roomManager.GetGridSpacePosition(roomData.xPosition + x, roomData.yPosition + y).GetComponent<RoomData>().currentGridSpace.GetComponent<EmptyData>();

        if (emptyData.roomObj == null)
        {
            return;
        }
        else
        {
            playerManager.roomToMove = emptyData.roomObj;
        }        
    }
}
