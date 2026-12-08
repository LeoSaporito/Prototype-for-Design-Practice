using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject playerRoomSelectionOutlinePrefab;
    [SerializeField] private Transform[] playerSpawnPoints;
    [SerializeField] private Transform[] selectionOutlineSpawnPoints;

    private bool player1Joined = false;
    private bool player2Joined = false;

    public Color[] playerColor = new Color[] { Color.blue, Color.red };

    public int maxPlayers = 2;
    public HashSet<InputDevice> joinedDevices = new HashSet<InputDevice>();

    public GameObject player1;
    public GameObject player2;

    private void Awake()
    {
        //Singleton
        int numberOfPlayerInputManagers = FindObjectsByType<PlayerInputManager>(FindObjectsSortMode.None).Length;

        if (numberOfPlayerInputManagers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        player1Joined = false;
        player2Joined = false;
    }
    void Update()
    {
        if(joinedDevices.Count >= maxPlayers) { return; }

        foreach (var gamePad in Gamepad.all)
        {
            if (joinedDevices.Contains(gamePad)) { continue; }

            if (gamePad.buttonSouth.wasPressedThisFrame)
            {
                PlayerInput playerSpawned = SpawnPlayer(gamePad);
                PlayerManager playerManager = playerSpawned.GetComponent<PlayerManager>();
                SpriteRenderer spriteRenderer = playerSpawned.GetComponentInChildren<SpriteRenderer>();

                if (!player1Joined)
                {
                    playerManager.playerName = "Player 1";
                    spriteRenderer.color = playerColor[0];
                    
                    AddPlayerToLevelManager(playerManager);

                    player1Joined = true;
                }
                else if (!player2Joined)
                {
                    playerManager.playerName = "Player 2";
                    spriteRenderer.color = playerColor[1];

                    AddPlayerToLevelManager(playerManager);
                    
                    player2Joined = true;
                }
            }
        }
    }

    private PlayerInput SpawnPlayer(Gamepad gamePad)
    {
        int playerIndex = joinedDevices.Count;

        PlayerInput newPlayer = PlayerInput.Instantiate(playerPrefab,
            playerIndex: playerIndex,
            controlScheme: "Gamepad",
            pairWithDevice: gamePad);

        GameObject selectionOutline = Instantiate(playerRoomSelectionOutlinePrefab, 
            selectionOutlineSpawnPoints[playerIndex].position, 
            Quaternion.identity);

        newPlayer.transform.position = playerSpawnPoints[playerIndex].position;

        newPlayer.GetComponent<PlayerManager>().roomSelect = selectionOutline;

        joinedDevices.Add(gamePad);

        return newPlayer;
    }

    private void AddPlayerToLevelManager(PlayerManager playerManager)
    {
        LevelManager levelManager = FindFirstObjectByType<LevelManager>();

        if (levelManager.player1 == null)
        {
            levelManager.player1 = playerManager;       
        }
        else
        {
            levelManager.player2 = playerManager;
        }

        levelManager.PlayerAdded(playerManager);
    }
}
