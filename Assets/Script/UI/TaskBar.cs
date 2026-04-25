using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class TaskBar : MonoBehaviour
{
    public static TaskBar Instance;

    [HideInInspector]
    public CardList cardList;
    private int[] ints;

    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        cardList = GetComponent<CardList>();
    }

    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += GameSceneLoad;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= GameSceneLoad;
    }
    private void GameSceneLoad()
    {
        cardList.cardList.Clear();
    }

    public void AddCard(Card card)
    {
        float x = cardList.coordinateList[0].x;
        float y = cardList.coordinateList[0].y;
        float diff_x = cardList.coordinateList[0].diff_x;

        if(cardList.cardList.Count >= cardList.coordinateList[0].num)
        {
            Debug.Log("卡牌已满");
            return;
        }

        cardList.cardList.Add(card);
        card.transform.SetParent(cardList.Card.transform);
        var rt = card.GetComponent<RectTransform>();
        rt.DOAnchorPos(new Vector3(x + diff_x * (cardList.cardList.Count-1), y, 0), 0.5f);
    }

    public void RemoveCard(Card card)
    {
        cardList.cardList.Remove(card);
        CardLibrary.Instance.ReSolve(card);

        float x = cardList.coordinateList[0].x;
        float y = cardList.coordinateList[0].y;
        float diff_x = cardList.coordinateList[0].diff_x;

        for(int i = 0; i < cardList.cardList.Count; i++)
        {
            var rt = cardList.cardList[i].GetComponent<RectTransform>();
            rt.DOAnchorPos(new Vector3(x + diff_x * i, y, 0), 0.5f);
        }

    }
}
