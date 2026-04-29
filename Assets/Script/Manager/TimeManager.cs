using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [SerializeField]
    private float gameTime;
    private bool isPlaying;

    [Header("广播")]
    public TBSpawnEventSO tbSpawnEventSO;
    [Header("游戏进程广播")]
    public VoidEventSO GameStartEventSO;
    public VoidEventSO GameWinEvent;
    [Header("监听")]
    public VoidEventSO GamePlayEventSO;
    public VoidEventSO GameOverEventSO;
    public Slider gameTimeSlider;

    [SerializeField]
    public List<TimeNode> Nodes = new List<TimeNode>();
    private List<float> timeRecord = new List<float>();

    [HideInInspector]
    public float currentTime;




    private void Awake()
    {
        Instance = this;
        isPlaying = false;

        if (gameTimeSlider != null)
        {
            //Slider进度的一个控制
            gameTimeSlider.maxValue = gameTime;
        }
        
    }
    private void OnEnable()
    {
        GamePlayEventSO.OnEventRaised += GameStartPlay;
        GameOverEventSO.OnEventRaised += () => { isPlaying = false; };
    }
    private void OnDisable()
    {
        GamePlayEventSO.OnEventRaised -= GameStartPlay;
        GameOverEventSO.OnEventRaised -= () => { isPlaying = false; };
    }

    private void Start()
    {
        GameStartEventSO.RaiseEvent();
    }

  

    private void Update()
    {
        if(!isPlaying) 
            return;

        //每秒进行一个计时
        currentTime += Time.deltaTime;

        if(gameTimeSlider != null)
            gameTimeSlider.value = currentTime;

        CheckTimeNode();

        if (SceneChange.instance.currentMode == Game_Mode.NormalGame)
        {
            if (currentTime >= gameTime && TBManager.instance.TBNumber == 0)
            {
                //游戏胜利
                GameWinEvent.RaiseEvent();
                Debug.Log("游戏胜利");
                isPlaying = false;
                Time.timeScale = 0f; //暂停游戏
            }
        }
    }

    private void CheckTimeNode()
    {
        //检测是否到了出僵尸的一个时间
        
        foreach(var node in Nodes)
        {
            if (currentTime >= node.timeTrigger && !timeRecord.Contains(node.timeTrigger))
            {
                tbSpawnEventSO.RaisedEvent(node.tBSpawn);
                timeRecord.Add(node.timeTrigger);//记录，此节点已经触发过了，不要重复触发
            }
        }
    }



    private void GameStartPlay()
    {
        currentTime = 0f;
        isPlaying = true;
        if (gameTimeSlider != null)
        {
            //Slider进度的一个控制
            gameTimeSlider.maxValue = gameTime;
        }

    }
}
