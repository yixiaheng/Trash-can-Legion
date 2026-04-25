using UnityEngine;
using UnityEngine.Tilemaps;
public class GameTileMap : MonoBehaviour
{
    private Tilemap tilemap;

    [Header("监听")]
    public VoidEventSO GameStartEventSO;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }
    private void OnEnable()
    {
        GameStartEventSO.OnEventRaised += GameStart;
    }
    private void OnDisable()
    {
        GameStartEventSO.OnEventRaised -= GameStart;
    }
    private void GameStart()
    {
        MouseManager.instance.tilemap = tilemap; //将Tilemap传递给MouseManager
    }
}
