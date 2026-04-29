using UnityEngine;
using System.Collections;
using System.Collections.Generic;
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

public enum PerfabType
{
    TB,
    Plant
}
public enum CardID
{
    Pom,
    Bronya,
    Dr_Ratio,
    Bryson_Baugus,

    TB,
    GlassTB,
    BucketLidTB

}

//1是冷却状态，2是购买状态
public class Card : MonoBehaviour
{
    public static Dictionary<CardID, Card> cardDic = new Dictionary<CardID, Card>();

    [HideInInspector]public GameState gameState;
    [HideInInspector]public CardType_1 cardType_1;
    [HideInInspector]public  CardType_2 cardType_2;

    public PerfabType perfabType;
    public CardID cardID;
    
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
    [HideInInspector]public ObjectPool<GameObject> object_pool;
    public GameObject object_Prefab;

    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO GamePlayEvent;
    public VoidEventSO GameOverEvent;
    public VoidEventSO GameWinEventSO;
    public VoidEventSO SceneOverEventSO;

    [Header("广播")]
   
    public VoidEventSO OnMouseClick;

    

    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += SceneChangeStart;
        GamePlayEvent.OnEventRaised += GameStartPlay;
        GameOverEvent.OnEventRaised += SceneChangeEnd;
        GameWinEventSO.OnEventRaised += SceneChangeEnd;
        SceneOverEventSO.OnEventRaised += SceneOver;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= SceneChangeStart;
        GamePlayEvent.OnEventRaised -= GameStartPlay;
        GameOverEvent.OnEventRaised -= SceneChangeEnd;
        GameWinEventSO.OnEventRaised -= SceneChangeEnd;
        SceneOverEventSO.OnEventRaised -= SceneOver;
    }
    protected void Awake()
    {
       if(!cardDic.ContainsKey(cardID))
       {
           cardDic.Add(cardID, this);
       }
       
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
        //if (object_pool != null)
        //{
        //    object_pool.Clear();
        //    object_pool = null;
        //}
        //if (ParentObject != null)
        //{
        //    Destroy(ParentObject);
        //    ParentObject = null;
        //}

        gameState = GameState.Playing;
        coolingTimer = cooling;
        joinCooling = true;
        cardType_1 = CardType_1.Loading;
        cardType_2 = CardType_2.NotForPurChase;

        if(object_pool == null)
        {
            object_pool = new ObjectPool<GameObject>(
            createFunc: CreateObject,
            actionOnGet: OnGetObejct,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObect,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
            );
        }
        if(ParentObject == null)
            ParentObject = new GameObject(cardID.ToString() + "Pool");

    }
    public void SceneChangeEnd()
    {
        gameState = GameState.GameOver;
        
    }
    public void SceneOver()
    {
        if (object_pool != null)
        {
            object_pool.Clear();
            object_pool = null;
        }
        if (ParentObject != null)
        {
            Destroy(ParentObject);
            ParentObject = null;
        }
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
        if (gameState == GameState.Start)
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
            if (MouseManager.instance.@object != null)
            {
                
                return;
            }

            if (cardType_1 == CardType_1.LoadComplete && cardType_2 == CardType_2.CanPurChase)
            {
                GameObject @object = object_pool.Get();

                MouseManager.instance.@object = @object;
                MouseManager.instance.card = this;
                OnMouseClick.RaiseEvent();

                switch (perfabType)
                {
                    case PerfabType.TB:
                        var TBComp = @object.GetComponent<TrailBlazer>();
                        TBModeManager.instance.Image.SetActive(true);
                        
                        
                        break;
                    case PerfabType.Plant:
                        var plantComp = @object.GetComponent<Plant>();
                        if (plantComp != null)
                        {
                            plantComp.card = this;
                            plantComp.SetStart();
                        }
                        else
                        {
                            Debug.LogError("Plant prefab 上没有挂 Plant 组件");
                        }
                        break;
                }
            }
        }
    }
    
    public GameObject GetCardObject()
    {
        if (object_pool == null)
        {
            object_pool = new ObjectPool<GameObject>(
            createFunc: CreateObject,
            actionOnGet: OnGetObejct,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObect,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
            );
        }
        if (ParentObject == null)
            ParentObject = new GameObject(cardID.ToString() + "Pool");

        GameObject @object = object_pool.Get();

        var object_Comp = @object.GetComponent<Plant>();
        if (object_Comp != null)
        {
            object_Comp.card = this;
            object_Comp.SetStart();
        }
        else
        {
            Debug.LogError("Plant prefab 上没有挂 Plant 组件");
        }
        return @object;
    }


    private GameObject CreateObject()
    {
        var @object = Instantiate(object_Prefab, ParentObject.transform);

        //目的是为了让plant可以访问到对应的card组件
        var object_Comp = @object.GetComponent<Plant>();
        if (object_Comp != null)
        {
            object_Comp.card = this;
        }
        

        return @object;
    }
    private void OnGetObejct(GameObject @object)
    {
        @object.SetActive(true);
        //设置植物位置等
        
    }
    private void OnReleaseObject(GameObject @object)
    {
        @object.SetActive(false);
        //重置植物状态等
    }
    private void OnDestroyObect(GameObject @object)
    {
        Destroy(@object);
    }
}


