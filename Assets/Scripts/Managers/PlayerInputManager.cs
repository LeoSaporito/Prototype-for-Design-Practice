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

            if (gamePad.buttonEast.wasPressedThisFrame)
            {

                if (!player1Joined)
                {
                    //Spawn player
                    PlayerInput playerSpawned = Player(gamePad, 0);
                    playerSpawned.GetComponent<PlayerManager>().playerName = "Player 1";
                                       
                    //Spawn outline
                    GameObject selectOutlineSpawned = SelectOutline(0);
                    
                    //Initialize select outline to the PlayerManager script
                    playerSpawned.GetComponent<PlayerManager>().roomSelect = selectOutlineSpawned;
                   
                    player1Joined = true;
                }
                else if (!player2Joined)
                {
                    //Spawn player
                    PlayerInput playerSpawned = Player(gamePad, 1);
                    playerSpawned.GetComponent<PlayerManager>().playerName = "Player 1";

                    //Spawn outline
                    GameObject selectOutlineSpawned = SelectOutline(1);

                    //Initialize select outline to the PlayerManager script
                    playerSpawned.GetComponent<PlayerManager>().roomSelect = selectOutlineSpawned;

                    player2Joined = true;
                }
            }
        }
    }
    private PlayerInput Player(Gamepad gamePad, int index)
    {
        int playerIndex = joinedDevices.Count;

        //Spawn player
        PlayerInput newPlayer = PlayerInput.Instantiate(playerPrefab,
            playerIndex: playerIndex,
            controlScheme: "Gamepad",
            pairWithDevice: gamePad);

        //Set color of outline
        SpriteRenderer playerSpriteRenderer = newPlayer.GetComponentInChildren<SpriteRenderer>();
        playerSpriteRenderer.color = playerColor[index];
        
        //Set position of player
        PlayerManager playerManager = newPlayer.GetComponent<PlayerManager>();
        newPlayer.transform.position = playerSpawnPoints[index].position;

        AddPlayerToLevelManager(playerManager);

        joinedDevices.Add(gamePad);

        return newPlayer;
    }
    private GameObject SelectOutline(int playerIndex)
    {        
        //Spawn outline
        GameObject selectionOutline = Instantiate(playerRoomSelectionOutlinePrefab,
            selectionOutlineSpawnPoints[playerIndex].position,
            Quaternion.identity);

        //Set color of outline
        SpriteRenderer selectOutlineSpriteRenderer = selectionOutline.GetComponent<SpriteRenderer>();
        selectOutlineSpriteRenderer.color = playerColor[playerIndex];

        return selectionOutline;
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
