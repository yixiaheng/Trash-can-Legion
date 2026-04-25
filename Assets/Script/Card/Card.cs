using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine.Pool;
public enum CardType_1
{
    Loading,
    LoadComplete
}
public enum CardType_2
{ 
    CanPurChase,
    NotForPurChase
}

//1是冷却状态，2是购买状态
public class Card : MonoBehaviour
{
    [HideInInspector]public GameState gameState;
    [HideInInspector]public CardType_1 cardType_1;
    [HideInInspector]public  CardType_2 cardType_2;
    public string cardName;
    public float cooling;
    [HideInInspector]public bool joinCooling;
    public int needXQ;
    public int health;
   
    public Image coolingImage;
    public int ListNumber;//在卡牌列表中的位置，从0开始


    [HideInInspector]public float coolingTimer;

    [HideInInspector] public bool isChoosed;//在选卡界面，是否被选中

    [Header("对象池")]
    private GameObject ParentObject;
    [HideInInspector]public ObjectPool<GameObject> plantPool;
    public GameObject plantPrefab;

    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO GamePlayEvent;
    public VoidEventSO GameOverEvent;
    public VoidEventSO GameWinEventSO;

    [Header("广播")]
   
    public VoidEventSO OnMouseClick;

    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += SceneChangeStart;
        GamePlayEvent.OnEventRaised += GameStartPlay;
        GameOverEvent.OnEventRaised += SceneChangeEnd;
        GameWinEventSO.OnEventRaised += SceneChangeEnd;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= SceneChangeStart;
        GamePlayEvent.OnEventRaised -= GameStartPlay;
        GameOverEvent.OnEventRaised -= SceneChangeEnd;
        GameWinEventSO.OnEventRaised -= SceneChangeEnd;
    }
    protected void Awake()
    {
        //coolingTimer = cooling;
        //joinCooling = true;
        //cardType_1 = CardType_1.Loading;
        //cardType_2 = CardType_2.NotForPurChase;

        //plantPool = new ObjectPool<GameObject>(
        //    createFunc: CreatePlant,
        //    actionOnGet: OnGetPlant,
        //    actionOnRelease: OnReleasePlant,
        //    actionOnDestroy: OnDestroyPlant,
        //    collectionCheck: true,
        //    defaultCapacity: 10,
        //    maxSize: 50
        //);

        //因为Card不会销毁，所以用SceneChangeStart()，代替Awake,在SceneChange中调用
        //确保进入新场景的时候都可以再次初始化
    }
    private void Update()
    {
        switch (gameState)
        {
            case GameState.Start:
                break;
            case GameState.Playing:
                //仅在Playing状态下检测星琼和冷却时间
                Detect();
                break;
            case GameState.GameOver:
                break;
        }
    }

    public void SceneChangeStart()
    {
        gameState = GameState.Start;
        coolingTimer = 0;
        isChoosed = false;
    }
    public void GameStartPlay()
    {
        if (plantPool != null)
        {
            plantPool.Clear();
            plantPool = null;
        }
        if (ParentObject != null)
        {
            Destroy(ParentObject);
            ParentObject = null;
        }

        gameState = GameState.Playing;
        coolingTimer = cooling;
        joinCooling = true;
        cardType_1 = CardType_1.Loading;
        cardType_2 = CardType_2.NotForPurChase;
        plantPool = new ObjectPool<GameObject>(
            createFunc: CreatePlant,
            actionOnGet: OnGetPlant,
            actionOnRelease: OnReleasePlant,
            actionOnDestroy: OnDestroyPlant,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
        );
        ParentObject = new GameObject(cardName + "Pool");
    }
    public void SceneChangeEnd()
    {
        gameState = GameState.GameOver;
        
    }

    //检测星琼是否满足条件
    private void Detect()
    {
        //检查星琼
        if(XingQiongManager.Instance.xingQiong >= needXQ)
        {
            cardType_2 = CardType_2.CanPurChase;
        }
        else
        {
            cardType_2 = CardType_2.NotForPurChase;
        }

        //检查时间
        if(joinCooling)
        {
            coolingTimer -= Time.deltaTime;
            coolingImage.fillAmount = coolingTimer / cooling;
            if (coolingTimer <= 0)
            {
                cardType_1 = CardType_1.LoadComplete;
                joinCooling = false;
            }
        }
    }

    public void OnMouseDown()
    {
        if(gameState == GameState.Start)
        {
            if(!isChoosed)
            {
                TaskBar.Instance.AddCard(this);
                isChoosed = true;
                //选卡界面，点击卡牌，选中卡牌
            }
            else
            {
                TaskBar.Instance.RemoveCard(this);
                isChoosed = false;
                //选卡界面，点击已选中的卡牌，取消选中
            }
        }
        else if (gameState == GameState.Playing)
        {
            if (MouseManager.instance.plant != null)
            {
                //如果此时鼠标上已经有植物了，就不允许再点击卡牌了
                return;
            }

            if (cardType_1 == CardType_1.LoadComplete && cardType_2 == CardType_2.CanPurChase)
            {

                MouseManager.instance.plant = plantPool.Get();
                MouseManager.instance.card = this;
                OnMouseClick.RaiseEvent();

                var plantComp = MouseManager.instance.plant.GetComponent<Plant>();
                if (plantComp != null)
                {
                    plantComp.card = this;
                    plantComp.SetStart();
                }
                else
                {
                    Debug.LogError("Plant prefab 上没有挂 Plant 组件");
                }
                //识别对应的plants种类，从对象池中得到一个新的对象，放在鼠标位置，跟随鼠标移动
            }
        }
    }
    


    private GameObject CreatePlant()
    {
        var plant = Instantiate(plantPrefab, ParentObject.transform);

        //目的是为了让plant可以访问到对应的card组件
        var plantComp = plant.GetComponent<Plant>();
        if (plantComp != null)
        {
            plantComp.card = this;
        }
        

        return plant;
    }
    private void OnGetPlant(GameObject plant)
    {
        plant.SetActive(true);
        //设置植物位置等
        
    }
    private void OnReleasePlant(GameObject plant)
    {
        plant.SetActive(false);
        //重置植物状态等
    }
    private void OnDestroyPlant(GameObject plant)
    {
        Destroy(plant);
    }
}


