using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Awake()
    {
        //Singleton
        int numberOfGameManagers = FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length;

        if (numberOfGameManagers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
