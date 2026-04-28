using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;

public abstract class Plant : MonoBehaviour, Row
{

    //记录这个植物被放置在了哪个格子上
    [HideInInspector]
    public int x;
    [HideInInspector]
    public int y;

    //一个私有card
    [HideInInspector]
    public Card card;
    protected bool isDead = false;
    public bool isPlaced = false;

    [Header("游戏开始")]
    public VoidEventSO GamePlayEventSO;
    [HideInInspector]
    public bool startPlay;

    public int rowIndex { set; get; }

    protected virtual void Update()
    {
        if (!isPlaced) return;
    }

    protected virtual void Die()
    {
        if (isDead) return;

        isDead = true;
        isPlaced = false;
        Coordinate.instance.arr[y, x] = 0;
        card.object_pool.Release(gameObject);

    }   
    public virtual void SetStart()
    {
        isPlaced = false;
    }
    public virtual void BePlaced()
    {
        isPlaced = true;
    }
}
