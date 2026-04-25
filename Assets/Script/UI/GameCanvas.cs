using UnityEngine;

public class GameCanvas : MonoBehaviour
{
    private CanvasGroup canvasGroup;

    public CanvasGroup WinGroup;
    public CanvasGroup OverGroup;

    public VoidEventSO GameStartEventSO;
    public VoidEventSO GameWinEventSO;
    public VoidEventSO GameOverEventSO;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f; // 初始时隐藏UI
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
    private void OnEnable()
    {
        GameStartEventSO.OnEventRaised += GameStart;
        GameWinEventSO.OnEventRaised += ShowGameWinUI;
        GameOverEventSO.OnEventRaised += ShowGameOverUI;
    }
    private void OnDisable()
    {
        GameStartEventSO.OnEventRaised -= GameStart;
        GameWinEventSO.OnEventRaised -= ShowGameWinUI;
        GameOverEventSO.OnEventRaised -= ShowGameOverUI;
    }

    private void ShowGameWinUI()
    {
        SetGroup(canvasGroup, true);
        
        SetGroup(WinGroup, true);
      
        SetGroup(OverGroup, false);
    }
    private void ShowGameOverUI()
    {
        SetGroup(canvasGroup, true);

        SetGroup(WinGroup, false);

        SetGroup(OverGroup, true);
    }
    private void GameStart()
    {
        SetGroup(canvasGroup, false);

        SetGroup(WinGroup, false);

        SetGroup(OverGroup, false);
    }

    private void SetGroup(CanvasGroup group, bool show)
    {
        group.alpha = show ? 1f : 0f;
        group.interactable = show;
        group.blocksRaycasts = show;

    }
}