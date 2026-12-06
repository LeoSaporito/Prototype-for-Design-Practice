using UnityEngine;

public class ScenesManager : MonoBehaviour
{
    private void Awake()
    {
        int numberOfScenesManagers = FindObjectsByType<ScenesManager>(FindObjectsSortMode.None).Length;

        if (numberOfScenesManagers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
