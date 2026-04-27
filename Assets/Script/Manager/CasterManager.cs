using System;
using UnityEngine;
using UnityEngine.Pool;
public class CasterManager : MonoBehaviour
{
    [SerializeField]
    private GameObject casterPerfab;

    [Header("监听")]
    public VoidEventSO GameStartEventSO;
    public VoidEventSO SceneOverEventSO;

    [HideInInspector]
    public ObjectPool<GameObject> CasterPool;

    private GameObject ParentObject;

    private void Awake()
    {
        //CasterPool = new ObjectPool<GameObject>(
        //    createFunc: CreateCaster,
        //    actionOnGet: OnGetCaster,
        //    actionOnRelease: OnReleaseCaster,
        //    actionOnDestroy: OnDestroyCaster,
        //    collectionCheck: true,
        //    defaultCapacity: 10,
        //    maxSize: 100
        //);

        //ParentObject = new GameObject("CasterManager");
    }

    private void OnEnable()
    {
        GameStartEventSO.OnEventRaised += GameStartPlay;
        SceneOverEventSO.OnEventRaised += SceneOver;
    }
    private void OnDisable()
    {
        GameStartEventSO.OnEventRaised -= GameStartPlay;
        SceneOverEventSO.OnEventRaised -= SceneOver;
    }
    private void GameStartPlay()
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
    }

    private GameObject CreateCaster()
    {
        if(ParentObject == null)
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
        var caster = Instantiate(casterPerfab, ParentObject.transform);
        return caster;
    }
    private void OnGetCaster(GameObject caster)
    {
        caster.SetActive(true);
        caster.GetComponent<Caster>().manager = this;
    }
    private void OnReleaseCaster(GameObject caster)
    {
        caster.SetActive(false);
    }

    private void OnDestroyCaster(GameObject caster)
    {
        Destroy(caster);
    }

    private void SceneOver()
    {
        if (CasterPool != null)
        {
            CasterPool.Clear();
            CasterPool = null;
        }
        if(ParentObject != null)
        {
            Destroy(ParentObject);
            ParentObject = null;
        }
    }


}
