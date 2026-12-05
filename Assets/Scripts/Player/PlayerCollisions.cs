using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Room"))
        {
            
        }
    }
}
