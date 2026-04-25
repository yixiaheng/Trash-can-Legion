using UnityEngine;
using TMPro;
using System;
using UnityEngine.Pool;
public class XingQiongManager : MonoBehaviour
{
    public static XingQiongManager Instance;
    public int xingQiong;
    public TextMeshProUGUI xiongQiongText;

    [Header("监听")]
    public IntEventSO XQChange;
    public VoidEventSO GameSceneLoadEventSO;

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

        //xingQiong = 100;
    }

    public void SetStartXQ(int XQ)
    {
        xingQiong = XQ;
        xiongQiongText.text = xingQiong.ToString();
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

    private GameObject CreateXQ()
    {
        var xq = Instantiate(XQPerfab, xqPoolParent);
        return xq;
    }

    private void OnEnable()
    {
        XQChange.OnEventRaised += ChangeXQ;
        GameSceneLoadEventSO.OnEventRaised += SetStartXQ;
    }
    private void OnDisable()
    {
        XQChange.OnEventRaised -= ChangeXQ;
        GameSceneLoadEventSO.OnEventRaised -= SetStartXQ;
    }

    private void ChangeXQ(int XQ)
    {
        xingQiong += XQ;
        xiongQiongText.text = xingQiong.ToString();
    }

    private void SetStartXQ()
    {
        SetStartXQ(50);
    }
}
