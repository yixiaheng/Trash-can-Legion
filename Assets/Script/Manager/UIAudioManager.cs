using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIAudioManager : MonoBehaviour
{
    [Header("UI三个音效（拖入你的AudioDefination）")]
    public AudioDefination btnEnterAudio;   //鼠标进入
    public AudioDefination btnExitAudio;    //鼠标离开
    public AudioDefination btnClickAudio;   //鼠标点击

    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO MenuSceneLoadEventSO;
    private void Start()
    {
        AddButtonsAudioEvent();
    }
    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += AddButtonsAudioEvent;
        MenuSceneLoadEventSO.OnEventRaised += AddButtonsAudioEvent;

    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= AddButtonsAudioEvent;
        MenuSceneLoadEventSO.OnEventRaised -= AddButtonsAudioEvent;
    }
    private void AddButtonsAudioEvent()
    {
        //【批量查找场景里所有Button】Object.FindObjectsByTyoe
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (var btn in allButtons)
        {
            //给每个按钮动态添加事件监听
            AddButtonAudioEvent(btn);
        }
    }

    //给单个按钮绑定三种音效事件
    private void AddButtonAudioEvent(Button btn)
    {
        //获取按钮的事件接口
        EventTrigger trigger = btn.GetComponent<EventTrigger>();
        if (trigger == null) trigger = btn.gameObject.AddComponent<EventTrigger>();

        ////1.鼠标进入 PointerEnter
        //EventTrigger.Entry enter = new EventTrigger.Entry();
        //enter.eventID = EventTriggerType.PointerEnter;
        //enter.callback.AddListener((data) => btnEnterAudio.PlayAudioClip());
        //trigger.triggers.Add(enter);

        ////2.鼠标离开 PointerExit
        //EventTrigger.Entry exit = new EventTrigger.Entry();
        //exit.eventID = EventTriggerType.PointerExit;
        //exit.callback.AddListener((data) => btnExitAudio.PlayAudioClip());
        //trigger.triggers.Add(exit);

        //3.点击事件 PointerClick
        EventTrigger.Entry click = new EventTrigger.Entry();
        click.eventID = EventTriggerType.PointerClick;
        click.callback.AddListener((data) => btnClickAudio.PlayAudioClip());
        trigger.triggers.Add(click);
    }
}