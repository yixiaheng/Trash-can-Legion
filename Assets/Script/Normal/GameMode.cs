using UnityEngine;

public enum GameModeEnum
{
    NormalPlant,
    Zombie
}

public class GameMode : MonoBehaviour
{
    public static GameMode Instance;

    public GameModeEnum mode;

    private void Awake()
    {
        Instance = this;
    }
}
