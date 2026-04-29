using System;
using UnityEngine;
using UnityEngine.Pool;
public class CasterManager : MonoBehaviour
{
    

    [SerializeField]
    private GameObject casterPerfab;

    [Header("监听")]
    public VoidEventSO GamePlayEventSO;
    public VoidEventSO GameOverEventSO;
    public VoidEventSO GameWinEventSO;

    [HideInInspector]
    public ObjectPool<GameObject> CasterPool;

    private GameObject ParentObject;

    private void OnEnable()
    {
        GamePlayEventSO.OnEventRaised += CreatePool;
        GameOverEventSO.OnEventRaised += GameOverWin;
        GameWinEventSO.OnEventRaised += GameOverWin;
    }
    private void OnDisable()
    {
        GamePlayEventSO.OnEventRaised -= CreatePool;
        GameOverEventSO.OnEventRaised -= GameOverWin;
        GameWinEventSO.OnEventRaised -= GameOverWin;
    }

    private void CreatePool()
    {
        if (ParentObject == null)
        {
            ParentObject = new GameObject("CasterManager");
        }
        if (CasterPool == null)
        {
            CasterPool = new ObjectPool<GameObject>(
                createFunc: CreateCaster,
                actionOnGet: OnGetCaster,
                actionOnRelease: OnReleaseCaster,
                actionOnDestroy: OnDestroyCaster,
                collectionCheck: true,
                defaultCapacity: 10,
                maxSize: 100
            );
        }

        for (int i = 0; i < 5; i++)
        {
            var caster = CasterPool.Get();
            CasterPool.Release(caster);
        }
    }

    //// 提供一个安全的访问入口，如果池子没创建，就在获取时创建
    //public ObjectPool<GameObject> GetPool()
    //{
    //    if (ParentObject == null)
    //    {
    //        ParentObject = new GameObject("CasterManager");
    //    }
    //    if (CasterPool == null)
    //    {
    //        CasterPool = new ObjectPool<GameObject>(
    //            createFunc: CreateCaster,
    //            actionOnGet: OnGetCaster,
    //            actionOnRelease: OnReleaseCaster,
    //            actionOnDestroy: OnDestroyCaster,
    //            collectionCheck: true,
    //            defaultCapacity: 10,
    //            maxSize: 100
    //        );
    //    }
    //    return CasterPool;
    //}

    private GameObject CreateCaster()
    {
        var caster = Instantiate(casterPerfab, ParentObject.transform);
        return caster;
    }
    private void OnGetCaster(GameObject caster)
    {
        if (caster == null) return;
        caster.SetActive(true);
        caster.GetComponent<Caster>().manager = this;
    }
    private void OnReleaseCaster(GameObject caster)
    {
        if(caster == null) return;
        caster.SetActive(false);
    }

    private void OnDestroyCaster(GameObject caster)
    {
        Destroy(caster);
    }

    private void GameOverWin()
    {
        if (CasterPool != null)
        {    
            CasterPool.Clear();
            CasterPool.Dispose();
            CasterPool = null; 
        }
        if(ParentObject != null)
        {
            Destroy(ParentObject);
            ParentObject = null;
        }
    }


}
