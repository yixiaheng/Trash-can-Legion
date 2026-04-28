using UnityEngine;
using TMPro;
using System;
using UnityEngine.Pool;
public class XingQiongManager : MonoBehaviour
{
    public static XingQiongManager Instance;
    public int xingQiong;
    public TextMeshProUGUI xiongQiongText;
    public TextMeshProUGUI CurrentXQText;//用于区分不同模式下的星琼显示

    [Header("监听")]
    public IntEventSO XQChange;
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO SceneOverEventSO;

    [Header("对象池")]
    public ObjectPool<GameObject> XQPool;
    public GameObject XQPerfab;
    private Transform xqPoolParent;

    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetStartXQ(int XQ)
    {
        xingQiong = XQ;
        CurrentXQText.text = xingQiong.ToString();
    }

   

    private void OnEnable()
    {
        XQChange.OnEventRaised += ChangeXQ;
        GameSceneLoadEventSO.OnEventRaised += SetStart;
        SceneOverEventSO.OnEventRaised += SceneOver;
    }
    private void OnDisable()
    {
        XQChange.OnEventRaised -= ChangeXQ;
        GameSceneLoadEventSO.OnEventRaised -= SetStart;
        SceneOverEventSO.OnEventRaised -= SceneOver;
    }

    private void ChangeXQ(int XQ)
    {
        xingQiong += XQ;
        CurrentXQText.text = xingQiong.ToString();
    }

    private void SetStart()
    {
        xqPoolParent = new GameObject("XQPool").transform;

        XQPool = new ObjectPool<GameObject>(
            createFunc: CreateXQ,
            actionOnGet: OnGetXQ,
            actionOnRelease: OnReleaseXQ,
            actionOnDestroy: OnDestroyXQ,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
        );



        if (SceneChange.instance.currentMode == Game_Mode.NormalGame)
        {
            CurrentXQText = xiongQiongText;
            SetStartXQ(50);
        }
        else if (SceneChange.instance.currentMode == Game_Mode.TrailBlazerGame)
        {
            CurrentXQText =TBModeManager.instance.XQText;
            int XQNumber = TBModeManager.instance.StartXQ;
            SetStartXQ(XQNumber);
        }
    }

    private void SceneOver()
    {
        xingQiong = 0;
        CurrentXQText.text = xingQiong.ToString();
        if (XQPool != null)
        {
            XQPool.Clear();
            XQPool = null;
        }
            
    }
    private GameObject CreateXQ()
    {
        var xq = Instantiate(XQPerfab, xqPoolParent);
        return xq;
    }
    private void OnReleaseXQ(GameObject @object)
    {
        @object.SetActive(false);
    }

    private void OnDestroyXQ(GameObject @object)
    {
        Destroy(@object);
    }

    private void OnGetXQ(GameObject @object)
    {
       @object.SetActive(true);
       @object.GetComponent<XQ>().ResetState();
    }

}
