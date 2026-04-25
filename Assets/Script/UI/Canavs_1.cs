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

    public GameObject CardLibrary;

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
        canvasGroup.alpha = 1;
        CardLibrary.SetActive(false); //隐藏卡牌库界面
        canvasGroup.interactable = false; //禁止交互
        canvasGroup.blocksRaycasts = false;
    }
    private void GameStart()
    {
        CardLibrary.SetActive(true); //显示卡牌库界面
        canvasGroup.interactable = true; //允许交互
        canvasGroup.blocksRaycasts = true;

    }
    public void MakeSureStartGame()
    {
        CardLibrary.SetActive(false); //隐藏卡牌库界面
        canvasGroup.interactable = false; //禁止交互
        canvasGroup.blocksRaycasts = false;
        GameReadyOverEventSO.RaiseEvent(); //广播游戏准备完成事件
    }
   
    private void GamePlay()
    {
        canvasGroup.interactable = true; //允许交互
        canvasGroup.blocksRaycasts = true;
    }
    private void MenuSceneLoad()
    {
        canvasGroup.alpha = 0; //设置Canvas_1的透明度为0
        canvasGroup.interactable = false; //禁止交互
        canvasGroup.blocksRaycasts = false;
    }

}