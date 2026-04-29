using UnityEngine;

public class Canavs_1 : MonoBehaviour
{
    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO GameStartEventSO;
    public VoidEventSO GamePlayEventSO;

    public VoidEventSO MenuSceneLoadEventSO;
    
    [Header("广播")]
    public VoidEventSO GameReadyOverEventSO;

    public CanvasGroup LibraryGroup;

    [HideInInspector]
    public CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += GameSceneLoad;
        GameStartEventSO.OnEventRaised += GameStart;
        GamePlayEventSO.OnEventRaised += GamePlay;

        MenuSceneLoadEventSO.OnEventRaised += MenuSceneLoad;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= GameSceneLoad;
        GameStartEventSO.OnEventRaised -= GameStart;
        GamePlayEventSO.OnEventRaised -= GamePlay;

        MenuSceneLoadEventSO.OnEventRaised -= MenuSceneLoad;
    }
    private void GameSceneLoad()
    {
        switch(SceneChange.instance.currentMode)
        {
            case Game_Mode.NormalGame:

                canvasGroup.alpha = 1;
                LibraryGroup.alpha = 0;

                LibraryGroup.interactable = false;
                LibraryGroup.blocksRaycasts = false;

                canvasGroup.interactable = false; //禁止交互
                canvasGroup.blocksRaycasts = false;

                break;
            case Game_Mode.TrailBlazerGame:

                canvasGroup.alpha = 0;
                LibraryGroup.alpha = 0;

                LibraryGroup.interactable = false;
                LibraryGroup.blocksRaycasts = false;

                canvasGroup.interactable = false; //禁止交互
                canvasGroup.blocksRaycasts = false;
                

                break;
        }
    }
    private void GameStart()
    {
        switch (SceneChange.instance.currentMode)
        {
            case Game_Mode.NormalGame:
                LibraryGroup.alpha = 1;
                LibraryGroup.interactable = true;
                LibraryGroup.blocksRaycasts = true;

                canvasGroup.interactable = true; //允许交互
                canvasGroup.blocksRaycasts = true;
                break;
            case Game_Mode.TrailBlazerGame:
                LibraryGroup.alpha = 0;
                LibraryGroup.interactable = false;
                LibraryGroup.blocksRaycasts = false;

                canvasGroup.interactable = false; //禁止交互
                canvasGroup.blocksRaycasts = false;
                break;
        }
    }
    public void MakeSureStartGame()
    {
        switch (SceneChange.instance.currentMode)
        {
            case Game_Mode.NormalGame:
                LibraryGroup.alpha = 0;
                LibraryGroup.interactable = false;
                LibraryGroup.blocksRaycasts = false;

                canvasGroup.interactable = false; 
                canvasGroup.blocksRaycasts = false;
                GameReadyOverEventSO.RaiseEvent(); //广播游戏准备完成事件
                break;
            case Game_Mode.TrailBlazerGame:
                return;
        }

        if (SceneChange.instance.currentMode != Game_Mode.NormalGame)
        {
            return;
        }
    }
   
    private void GamePlay()
    {
        switch (SceneChange.instance.currentMode)
        {
            case Game_Mode.NormalGame:
                canvasGroup.interactable = true; //允许交互
                canvasGroup.blocksRaycasts = true;
                break;
            case Game_Mode.TrailBlazerGame:
                return;
        }
    }
    private void MenuSceneLoad()
    {
        if (SceneChange.instance.currentMode != Game_Mode.NormalGame)
        {
            return;
        }

        canvasGroup.alpha = 0; //设置Canvas_1的透明度为0
        canvasGroup.interactable = false; //禁止交互
        canvasGroup.blocksRaycasts = false;
    }

}