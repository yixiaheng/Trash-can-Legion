using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
[Serializable]
public class SetPlant
{
    public CardID cardID;
    public Vector3 worldPosition;
}



public class SetPlantBeforeManager : MonoBehaviour
{
    public static SetPlantBeforeManager instance;

    public Tilemap tilemap;

    public VoidEventSO AfterCoordinateInitEventSO;

    

    public List<SetPlant> setPlantList = new List<SetPlant>();

    private void Awake()
    {
        instance = this;
    }

    public void OnEnable()
    {
        AfterCoordinateInitEventSO.OnEventRaised += SetPlant_Before;
    }
    public void OnDisable()
    {
        AfterCoordinateInitEventSO.OnEventRaised -= SetPlant_Before;
    }

    private void SetPlant_Before()
    {
        foreach (var setPlant in setPlantList)
        {
            PlacedObject(setPlant.worldPosition, Card.cardDic[setPlant.cardID]);    
        }
    }
    private void PlacedObject(Vector3 worldPosition, Card card)
    {
        Vector3Int cellPosition = tilemap.WorldToCell(worldPosition);//世界坐标对应的cell网格坐标

        // arr is [row, col] => [y, x] with size [5,10]
        int x = cellPosition.x + 5;
        int y = cellPosition.y + 3;

        GameObject @object = card.GetCardObject();

        @object.GetComponent<Plant>().card = card;

        if (x >= 0 && x < 10 && y >= 0 && y < 5)
        {
            // arr uses [y, x]
            if (Coordinate.instance.arr[y, x] == 0)
            {
                if (card == null)
                {
                    Debug.Log("没有绑定Card");
                    return;
                }
                if (@object == null)
                {
                    Debug.Log("plant为空");
                    return;
                }


                //把植物放置在该处
                Coordinate.instance.arr[y, x] = 1;



                //获取格子大小，坐标
                Vector3 size = tilemap.layoutGrid.cellSize;
                Vector3 center = tilemap.GetCellCenterWorld(cellPosition);//网格坐标转变成标准世界坐标
                Vector3 objectPosition = center + new Vector3(0f, size.y * 0.3f, 0f);

                //位置放置，不在绑定鼠标，绑定的对象为努力了，把对象的isPlaced设置为true
                //并且让对象自身存储它的位置 
                @object.transform.position = objectPosition;


                var object_Comp = @object.GetComponent<Plant>();
                if (object_Comp != null)
                {
                    object_Comp.BePlaced(false); // 关卡预设的植物静默放置，不触发语音
                    // store indices consistent with arr[y, x]
                    object_Comp.x = x;
                    object_Comp.y = y;
                    object_Comp.rowIndex = y;
                }

                @object = null;
            }
        }
    }

    private void OnDrawGizmos()
    {
        foreach (var setPlant in setPlantList)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(setPlant.worldPosition, 0.2f);
        }
    }
}


