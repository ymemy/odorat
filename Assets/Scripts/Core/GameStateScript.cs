using UnityEngine;

public class GameStateScript : MonoBehaviour
{
    public static GameStateScript Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else
        {
            Destroy(gameObject);
        }
    }
}
