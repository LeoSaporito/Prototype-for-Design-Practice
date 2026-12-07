using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public bool startLevel;

    public PlayerManager player1;
    public PlayerManager player2;

    public GameObject player1RoomSelectionStart;
    public GameObject player2RoomSelectionStart;

    //public GameObject 
    private void Start()
    {
        startLevel = false;
    }
    void Update()
    {
        if (player1 != null && player2 != null && !startLevel)
        {
            StartLevel();
            startLevel = true;
        }
    }
    public void PlayerAdded(PlayerManager playerManager)
    {
        if (playerManager.playerName == "Player 1")
        {
            playerManager.roomToMove = player1RoomSelectionStart;
        }
        else
        {
            playerManager.roomToMove = player2RoomSelectionStart;
        }
    }
    private void StartLevel()
    {
        player1.enabled = true;
        player2.enabled = true;
    }
}
