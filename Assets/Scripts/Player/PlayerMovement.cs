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
    [Header("Room Selected Data")]
    public bool canMoveRoomSelect;
    public bool isRoomSelected;
    public GameObject roomSelectGridPosition;
    public RoomSelectData roomSelectData;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerManager = GetComponent<PlayerManager>();
        inputManager = GetComponent<InputManager>();

        roomSelectData = playerManager.roomSelect.GetComponent<RoomSelectData>();

        /*        canMoveRoom = true;
                canChangeRoom = true;*/
    }
    void Update()
    {
        /*        MoveRoomInput();
                ChangeRoomInput();*/

        MoveRoomSelectInput();
    }
    private void FixedUpdate()
    {
        //MovePlayer(inputManager.movePlayerInput);
    }

    // <<-------------- MOVING THE PLAYER -------------->> //
    /*public void MovePlayer(Vector2 directionalInput)
    {
        rb.linearVelocity = new Vector2(
            directionalInput.x * moveSpeed * Time.fixedDeltaTime,
            directionalInput.y * moveSpeed * Time.fixedDeltaTime);
    }*/

    // <<-------------- MOVING THE ROOMS -------------->> //
    /*private void MoveRoomInput()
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

        if (playerManager.playerName == "Player 1")
        {
            if (roomData.player == null && playerManager.roomToMove.transform.position.x < playerManager.roomManager.midpoint.transform.position.x)
            {
                RoomMovement(roomData, gridSpace);
            }
        }
    }
    private void RoomMovement(RoomData roomData, GameObject gridSpace)
    {
        playerManager.roomManager.EmptyRoomPosition(roomData.xPosition, roomData.yPosition, roomData.gameObject);
        playerManager.roomManager.SetRoomPosition(playerManager.roomToMove, gridSpace);
        roomData.MoveRoom(gridSpace.transform);

        if (!roomMidpointCheck)
        {
            playerManager.roomManager.RoomPassesMidpoint(playerManager.roomToMove);

            roomMidpointCheck = true;
        }
    }*/

    // <<-------------- CHANGING THE ROOMS -------------->> //
    /*private void ChangeRoomInput()
    {
        if (canChangeRoom)
        {
            //Change room up
            if (inputManager.changeRoomInput.y == 1)
            {
                ChangeRoom(0, 1);

                canChangeRoom = false;
            }
            //Change room down
            else if (inputManager.changeRoomInput.y == -1)
            {
                ChangeRoom(0, -1);

                canChangeRoom = false;
            }
            //Change room left
            else if (inputManager.changeRoomInput.x == -1)
            {
                ChangeRoom(-1, 0);            
                
                canChangeRoom = false;
            }
            //Change room right
            else if (inputManager.changeRoomInput.x == 1)
            {
                ChangeRoom(1, 0);            
                
                canChangeRoom = false;
            }
        }

        if (inputManager.changeRoomInput == Vector2.zero)
        {
            canChangeRoom = true;
        }
    }
    private void ChangeRoom(int xIncrement, int yIncrement)
    {
        RoomData roomData = playerManager.roomToMove.GetComponent<RoomData>();      

        int xPosition = roomData.xPosition;
        int yPosition = roomData.yPosition;

        int x = xPosition + xIncrement;
        int y = yPosition + yIncrement;

        //print(roomData.xPosition + x + ", " + (roomData.yPosition + y));
        
        while (playerManager.roomManager.PositionOnLevel(x, y) && playerManager.roomManager.GetGridSpacePosition(x, y).CompareTag("Empty"))
        {
            x += xIncrement;
            y += yIncrement;
        }

        if (playerManager.roomManager.PositionOnLevel(x, y) && 
            playerManager.roomManager.GetGridSpacePosition(x, y).CompareTag("Room") && 
            playerManager.roomManager.GetGridSpacePosition(x, y).transform.position.x < playerManager.roomManager.midpoint.transform.position.x)
        {
            playerManager.roomToMove = playerManager.roomManager.GetGridSpacePosition(x, y);
        }
    }*/

    // <<-------------- SELECTING ROOMS -------------->> //
    private void MoveRoomSelectInput()
    {
        if (canMoveRoomSelect)
        {
            //Move room up
            if (inputManager.moveRoomSelectInput.y >= 0.75f)
            {
                MoveRoomSelect(0, 1);

                canMoveRoomSelect = false;
            }
            //Move room down
            else if (inputManager.moveRoomSelectInput.y <= -0.75f)
            {
                MoveRoomSelect(0, -1);

                canMoveRoomSelect = false;
            }
            //Move room left
            else if (inputManager.moveRoomSelectInput.x <= -0.75f)
            {
                MoveRoomSelect(-1, 0);

                canMoveRoomSelect = false;
            }
            //Move room right
            else if (inputManager.moveRoomSelectInput.x >= 0.75f)
            {
                MoveRoomSelect(1, 0);

                canMoveRoomSelect = false;
            }
        }

        //Reset after room is move
        if (inputManager.moveRoomSelectInput.y < 0.75f && inputManager.moveRoomSelectInput.y > -0.75f &&
            inputManager.moveRoomSelectInput.x < 0.75f && inputManager.moveRoomSelectInput.x > -0.75f)
        {
            canMoveRoomSelect = true;
            roomMidpointCheck = false;
        }
    }
    private void MoveRoomSelect(int x, int y)
    {
        //Get the "grid position object" (its just an empty game object) the room select is on
        roomSelectGridPosition = roomSelectData.gridPosition;
        //Get the script on the empty object
        EmptyData emptyData = roomSelectGridPosition.GetComponent<EmptyData>();
        //Move the room select
        playerManager.roomSelect.transform.position = playerManager.roomManager.GetGridSpacePosition(emptyData.xPosition + x, emptyData.yPosition + y).transform.position;
    }
}
