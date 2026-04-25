using DG.Tweening;
using UnityEngine;

public class CardLibrary : MonoBehaviour
{
    public static CardLibrary Instance;

    CardList cardList;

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
        SetCard();
    }

    private void SetCard()
    {
        for(int i = 0; i < cardList.cardList.Count; i++)
        {
            Card temp = cardList.cardList[i];
            temp.transform.SetParent(cardList.Card.transform);

            temp.ListNumber = i;

            float x = cardList.coordinateList[i / 7].x + cardList.coordinateList[i / 7].diff_x * (i % 7);
            float y = cardList.coordinateList[i / 7].y;

            var rt = temp.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector3(x, y, 0); 
        }
    }
    
    //卡牌库中的卡牌不会被移除
    public void ReSolve(Card card)
    {
        card.transform.SetParent(cardList.Card.transform);

        int i = card.ListNumber;

        float x = cardList.coordinateList[i / 7].x + cardList.coordinateList[i / 7].diff_x * (i % 7);
        float y = cardList.coordinateList[i / 7].y;

        var rt = card.GetComponent<RectTransform>();
        rt.DOAnchorPos(new Vector3(x, y, 0), 0.5f);
    }

   
    
}
