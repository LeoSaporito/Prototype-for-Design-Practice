using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Vector2 movePlayerInput;
    public Vector2 moveRoomInput;
    public Vector2 changeRoomInput;

    private void Start()
    {
        //playerManager = GetComponent<PlayerManager>();
    }

    public void OnMovePlayer(InputAction.CallbackContext context)
    {
        movePlayerInput = context.ReadValue<Vector2>();
    }
    public void OnMoveRoom(InputAction.CallbackContext context)
    {
        moveRoomInput = context.ReadValue<Vector2>();
    }
    public void OnChangeRoom(InputAction.CallbackContext context)
    {
        changeRoomInput = context.ReadValue<Vector2>();
    }
}
