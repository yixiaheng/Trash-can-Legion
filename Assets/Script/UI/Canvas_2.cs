using UnityEngine;
using UnityEngine.UI;
public class Canvas_2 : MonoBehaviour
{
    public GameObject gameMenuInference;
    public GameObject slider;
    public Slider gameTimeSlider;

    public Slider BGMSlider;
    public Slider FXSlider;

    [HideInInspector]
    public CanvasGroup canvasGroup;

    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO GameStartEventSO;
    public VoidEventSO GamePlayEventSO;

    public VoidEventSO MenuSceneLoadEventSO;

    [Header("广播")]
    public VoidEventSO GameReadyOverEventSO;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += GameSceneLoad;
        GameStartEventSO.OnEventRaised += GameStart;
        GameReadyOverEventSO.OnEventRaised += GameReadyOver;
        GamePlayEventSO.OnEventRaised += GamePlay;

        MenuSceneLoadEventSO.OnEventRaised += MenuSceneLoad;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= GameSceneLoad;
        GameStartEventSO.OnEventRaised -= GameStart;
        GameReadyOverEventSO.OnEventRaised -= GameReadyOver;
        GamePlayEventSO.OnEventRaised -= GamePlay;

        MenuSceneLoadEventSO.OnEventRaised -= MenuSceneLoad;
    }
    public void GameSceneLoad()
    {
        switch(SceneChange.instance.currentMode)
        {
            case Game_Mode.NormalGame:

                slider.SetActive(false); //隐藏游戏进度条
                canvasGroup.interactable = false; //禁止交互
                canvasGroup.blocksRaycasts = false;

                break;
            case Game_Mode.TrailBlazerGame:
                slider.SetActive(false);
                break;
        }

        //都需要进行的操作
        canvasGroup.alpha = 1; //设置Canvas_2的透明度为1
        gameMenuInference.SetActive(false);
        gameTimeSlider.value = 0; //重置游戏进度条
        if(SceneChange.instance.currentMode == Game_Mode.NormalGame)
            TimeManager.Instance.gameTimeSlider = gameTimeSlider; //重置游戏时间
        

        //为Slider绑定当前音量值和事件
        MixerAudio.instance.mixer.GetFloat("BGM_Volume", out float BGMVolume);
        BGMSlider.value = Mathf.Pow(10, BGMVolume / 20);
        MixerAudio.instance.mixer.GetFloat("FX_Volume", out float FXVolume);
        FXSlider.value = Mathf.Pow(10, FXVolume / 20);
        BGMSlider.onValueChanged.AddListener(MixerAudio.instance.SetBGMVolume);
        FXSlider.onValueChanged.AddListener(MixerAudio.instance.SetFXVolume);
    }
    public void GameStart()
    {
        canvasGroup.interactable = true; //允许交互
        canvasGroup.blocksRaycasts = true;
    }
    public void GameReadyOver()
    {    
        canvasGroup.interactable = false; //禁止交互
        canvasGroup.blocksRaycasts = false;
    }
    public void GamePlay()
    {
        switch (SceneChange.instance.currentMode)
        {
            case Game_Mode.NormalGame:
                gameMenuInference.SetActive(false); //开始游戏时隐藏游戏菜单
                slider.SetActive(true); //显示游戏进度条
                canvasGroup.interactable = true; //允许交互
                canvasGroup.blocksRaycasts = true;
                break;
            case Game_Mode.TrailBlazerGame:
                gameMenuInference.SetActive(false); //开始游戏时隐藏游戏菜单
                slider.SetActive(false); //显示游戏进度条
                canvasGroup.interactable = true; //允许交互
                canvasGroup.blocksRaycasts = true;
                break;
        }

        
    }
    public void MenuSceneLoad()
    {
        canvasGroup.alpha = 0; //设置Canvas_2的透明度为0
        canvasGroup.interactable = false; //禁止交互
        canvasGroup.blocksRaycasts = false;
    }

    //绑定按钮
    public void LoadGameMenu()
    {
        Debug.Log("加载游戏菜单");
        Time.timeScale = 0; //暂停游戏
        gameMenuInference.SetActive(true); //显示游戏菜单
    }
    public void CloseGameMenu()
    {
        Time.timeScale = 1; //恢复游戏
        gameMenuInference.SetActive(false); //隐藏游戏菜单
    }


}
