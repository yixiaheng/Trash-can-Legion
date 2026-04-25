using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

[System.Serializable]
public class CoordinateRow
{
    public float x;
    public float y;
    public float diff_x;
    public int num;
}

public class CardList : MonoBehaviour
{
    public GameObject Card;

    public List<Card> cardList = new List<Card>();

    public List<CoordinateRow> coordinateList = new List<CoordinateRow>();

}
