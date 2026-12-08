using UnityEngine;
using UnityEngine.UIElements;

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
            playerManager.roomCurrentlyIn = other.gameObject;

            transform.SetParent(playerManager.roomCurrentlyIn.transform);
        }

        if (other.gameObject.CompareTag("Door"))
        {

        }
    }
}
