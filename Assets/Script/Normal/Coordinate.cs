using UnityEngine;

public class Coordinate : MonoBehaviour
{
    public static Coordinate instance;

    public VoidEventSO GameSceneLoadEvent;
    public VoidEventSO AfterCoordinateInit;

    public int[,] arr = new int[5, 10];
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnEnable()
    {
        GameSceneLoadEvent.OnEventRaised += OnGameSceneLoad;
    }
    private void OnDisable()
    {
        GameSceneLoadEvent.OnEventRaised -= OnGameSceneLoad;
    }

    private void OnGameSceneLoad()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                arr[i, j] = 0;
            }
        }
        AfterCoordinateInit.RaiseEvent();
    }
}
