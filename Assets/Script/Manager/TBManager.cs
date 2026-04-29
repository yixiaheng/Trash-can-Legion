﻿using System;
using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
public class TBManager : MonoBehaviour
{
    public static TBManager instance;
    private TBSpawner spawner;

    public LayerMask ParentMask;

    [Header("对象池")]
    private Dictionary<GameObject, ObjectPool<GameObject>> TBPools
        = new Dictionary<GameObject, ObjectPool<GameObject>>();
    private GameObject ParentObject;

    [Header("广播")]
    public VoidEventSO GameOverEvent;

    public Vector2 TrailBlazer_Win_1;
    public Vector2 TrailBlazer_Win_2;

    public int TBNumber;

    private void Awake()
    {
        instance = this;

        ParentObject = new GameObject("TBPools");
        ParentObject.tag = "Trailblazer";
        ParentObject.layer = ParentMask;

        spawner = GetComponent<TBSpawner>();

        Time.timeScale = 1.0f;

    }

    private void Update()
    {
        LineCheck();
    }

    public ObjectPool<GameObject> GetPool(GameObject prefab)
    {
        //不能直接用TBPools[prefab] == null，要用包含
        if (!TBPools.ContainsKey(prefab))
        {
            var pool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject go = Instantiate(prefab, ParentObject.transform);
                    go.name = prefab.name;
                    return go;
                },
                actionOnGet: (obj) => { obj.SetActive(true); },
                actionOnRelease: (obj) => { obj.SetActive(false); },
                actionOnDestroy: (obj) => { Destroy(obj.gameObject); },
                collectionCheck: true,
                defaultCapacity: 10,
                maxSize: 20
            );

            TBPools.Add(prefab, pool);

        }

        return TBPools[prefab];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(TrailBlazer_Win_1, TrailBlazer_Win_2);
    }
    private void LineCheck()
    {
        

        RaycastHit2D hit = Physics2D.Linecast(TrailBlazer_Win_1, TrailBlazer_Win_2, ParentMask);
        if (hit == true)
        {
            if (hit.transform.tag == "Trailblazer")
            {
                hit.transform.GetComponent<TrailBlazer>().Die();

                if (SceneChange.instance.currentMode != Game_Mode.NormalGame) return;
                Debug.Log("游戏结束");
                Time.timeScale = 0f; //暂停游戏
                GameOverEvent.RaiseEvent();
            }
        }
    }

}
