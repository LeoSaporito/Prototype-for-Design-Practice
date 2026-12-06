using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    public PlayerManager playerManager;

    private void Start()
    {
        playerManager = GetComponent<PlayerManager>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Room"))
        {
            playerManager.currentRoom = other.gameObject;

            transform.SetParent(playerManager.currentRoom.transform);
        }
    }
}
