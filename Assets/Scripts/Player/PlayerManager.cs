using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [Header ("Player Data")]
    public string playerName;
    public GameObject currentRoom;
    
    [Header ("References")]
    private InputManager inputManager;
    private PlayerMovement playerMovement;

    void Start()
    {
        inputManager = GetComponent<InputManager>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
    }
    private void FixedUpdate()
    {
        playerMovement.MovePlayer(inputManager.movePlayerInput);
    }
}
