using UnityEditor.EditorTools;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public PlayerManager playerManager;
    public InputManager inputManager;
    private Rigidbody2D rb;

    [Header("Data")]
    public float moveSpeed = 5f;
    [Header("Room Selected Data")]
    public bool canMoveRoomSelect;
    public GameObject roomSelectGridPosition;
    public RoomSelectData roomSelectData;
    public bool roomSelected;
    public AnimationCurve animationCurve;
    public float animationCurveProgress;
    public float animationCurveDuration;
    private Coroutine moveRoomSelectCoroutine;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerManager = GetComponent<PlayerManager>();
        inputManager = GetComponent<InputManager>();

        roomSelectData = playerManager.roomSelect.GetComponent<RoomSelectData>();
    }
    void Update()
    {
        MoveRoomSelectInput();
        MoveRoom();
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
        }
    }
    private void MoveRoomSelect(int x, int y)
    {
        //Get the "grid position object" (its just an empty game object) the room select is on
        roomSelectGridPosition = roomSelectData.gridPosition;
        //Get the script on the empty object
        EmptyData emptyData = roomSelectGridPosition.GetComponent<EmptyData>();

        //Get the data on the grid you want to move towards
        GameObject spaceToMoveInto = playerManager.roomManager.GetGridSpacePosition(emptyData.xPosition + x, emptyData.yPosition + y);
        EmptyData newEmptyData = spaceToMoveInto.GetComponent<EmptyData>();
        
        //Prevent the player from moving the room into a grid space that already has a room
        if (newEmptyData.roomObj != null && roomSelected) { return; }

        //Move the room select
        #region
        /*        if(moveRoomSelectCoroutine != null) { return; }
                else if (moveRoomSelectCoroutine == null) { moveRoomSelectCoroutine = StartCoroutine(MoveRoomSelectUpdate(spaceToMoveInto, x, y)); }*/
        #endregion
        playerManager.roomSelect.transform.position = spaceToMoveInto.transform.position;
    }
    private IEnumerator MoveRoomSelectUpdate(GameObject spaceToMoveInto, int x, int y)
    {
        while (animationCurveProgress < animationCurveDuration)
        {
            animationCurveProgress += Time.deltaTime;

            playerManager.roomSelect.transform.position = Vector3.Lerp(playerManager.roomSelect.transform.position,
                spaceToMoveInto.transform.position,
                animationCurve.Evaluate(animationCurveProgress / animationCurveDuration));

            yield return null;
        }

        animationCurveProgress = 0;
        moveRoomSelectCoroutine = null;
        yield return null;
    }
    public void SelectRoomInput()
    {
        //Prevent the player from selecting an empty grid space
        if(roomSelectData.room == null) { return; }
        //Prevent the player from moving the room that the other player is currently in
        if(roomSelectData.room.GetComponent<RoomData>().player != null) { return; }        

        if (roomSelectData.room != null && roomSelected == false && !PreventPastMidpointSelect())
        {
            roomSelected = true;
        }
        else if (roomSelected == true)
        {
            roomSelected = false;
        }
    }
    private void MoveRoom()
    {
        if (roomSelected)
        {
            playerManager.roomToMove = roomSelectData.room;
            playerManager.roomToMove.transform.position = roomSelectData.transform.position;
        }
        else
        {
            playerManager.roomToMove = null;
        }
    }
    //Prevent the player from selecting anything past the midpoint
    private bool PreventPastMidpointSelect()
    {
        string playerName = playerManager.playerName;

        if (playerName == "Player 1")
        {
            if (roomSelectData.transform.position.x > playerManager.roomManager.midpoint.transform.position.x)
            {
                return true;
            }
        }
        else if(playerName == "Player 2")
        {
            if (roomSelectData.transform.position.x < playerManager.roomManager.midpoint.transform.position.x)
            {
                return true;
            }
        }

        return false;
    }
}
