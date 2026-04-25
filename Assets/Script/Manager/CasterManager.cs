using System;
using UnityEngine;
using UnityEngine.Pool;
public class CasterManager : MonoBehaviour
{
    [SerializeField]
    private GameObject casterPerfab;

    [Header("监听")]
    public VoidEventSO GameStartEventSO;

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
    }
    private void OnDisable()
    {
        GameStartEventSO.OnEventRaised -= GameStartPlay;
    }
    private void GameStartPlay()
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

        ParentObject = new GameObject("CasterManager");
    }

    private GameObject CreateCaster()
    {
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



}
