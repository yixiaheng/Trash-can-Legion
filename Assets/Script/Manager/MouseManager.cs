using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections;


public class MouseManager : MonoBehaviour
{
    public static MouseManager instance;

    public Tilemap tilemap;

    private PlayerInput playerInput;
    public GameObject plant;
    public Card card;
    private bool MouseBind;//鼠标上是否绑定了植物

    [Header("广播")]
    public IntEventSO XQChange;

    [Header("监听")]
    public VoidEventSO OnMouseClick;
    public VoidEventSO GameSceneLoadEventSO;
    
    


    [HideInInspector]
    public int[,] arr = new int[5, 10];
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        playerInput = new PlayerInput();
    }
    private void Start()
    {
      
    }
    private void GameSceneLoad()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                arr[i, j] = 0;
            }
        }
    }
    private void OnEnable()
    {
        playerInput.Enable();
        playerInput.Mouse.LeftButton.performed += OnClickMouseLeft;
        playerInput.Mouse.RightButton.performed += OnClickMouseRight;

        OnMouseClick.OnEventRaised += MouseClick;
        GameSceneLoadEventSO.OnEventRaised += GameSceneLoad;
    }
    private void OnDisable()
    {
        playerInput.Disable();
        playerInput.Mouse.LeftButton.performed -= OnClickMouseLeft;
        playerInput.Mouse.RightButton.performed -= OnClickMouseRight;

        OnMouseClick.OnEventRaised -= MouseClick;
        GameSceneLoadEventSO.OnEventRaised -= GameSceneLoad;
    }
    private void Update()
    {
        if(MouseBind)
        {
            CheckMouseDown();
        }
    }

    private void MouseClick()
    {
        MouseBind = true;
    }
    private void CheckMouseDown()
    {   
        if(plant == null)
        {
            Debug.Log("plant没有成功绑定");
            return;
        }

        var mouse = Mouse.current;
        Vector2 screenPosition = mouse.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0f));
        worldPos.z = 0;
        plant.transform.position = worldPos;
    }

    private void OnClickMouseRight(InputAction.CallbackContext context)
    {
        if (MouseBind == false) return;
        if (plant == null) return;

        card.plantPool.Release(plant);
        MouseBind = false;
        plant = null;
    }

    private void OnClickMouseLeft(InputAction.CallbackContext context)
    {
        
        //如果当前鼠标有植物绑定
        if (MouseBind == true && plant != null)
        {
            var mouse = Mouse.current;
            Vector2 screenPosition = mouse.position.ReadValue();//鼠标在屏幕的坐标
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0f));//鼠标对应的世界坐标

            Vector3Int cellPosition = tilemap.WorldToCell(worldPosition);//世界坐标对应的cell网格坐标

            // arr is [row, col] => [y, x] with size [5,10]
            int x = cellPosition.x + 5;
            int y = cellPosition.y + 3;
            Debug.Log("放置的格子是：" + $"({x}, {y})");

            if (x >= 0 && x < 10 && y >= 0 && y < 5)
            {
                // arr uses [y, x]
                if (arr[y, x] == 0)
                {
                    if (card == null)
                    {
                        Debug.Log("没有绑定Card");
                        return;
                    }
                    if (plant == null)
                    {
                        Debug.Log("plant为空");
                        return;
                    }


                    //把植物放置在该处
                    arr[y, x] = 1;
                    XQChange.RaiseEvent(-card.needXQ);

                    //把card的冷却更新
                    card.joinCooling = true;
                    card.coolingTimer = card.cooling;
                    card.cardType_1 = CardType_1.Loading;


                    //获取格子大小，坐标
                    Vector3 size = tilemap.layoutGrid.cellSize;
                    Vector3 center = tilemap.GetCellCenterWorld(cellPosition);//网格坐标转变成标准世界坐标
                    Vector3 plantPosition = center + new Vector3(0f, size.y * 0.3f, 0f);

                    //位置放置，不在绑定鼠标，绑定的植物为努力了，把植物的isPlaced设置为true
                    //并且让植物自身存储它的位置
                    plant.transform.position = plantPosition;
                    MouseBind = false;

                    var plantComp = plant.GetComponent<Plant>();
                    if (plantComp != null)
                    {
                        plantComp.BePlaced();
                        // store indices consistent with arr[y, x]
                        plantComp.x = x;
                        plantComp.y = y;
                        plantComp.rowIndex = y;
                    }

                    plant = null;
                }
                else
                {
                    Debug.Log("该格子已经有植物了");
                    //card.plantPool.Release(plant);
                }
            }
            else
            {
                Debug.Log("点击位置超出范围");
                //card.plantPool.Release(plant);
            }
        }
        //如果当前鼠标没有植物绑定
        else
        {
            if(TryGetMouseClickedObject(out GameObject clickedObj))
            {
                if(clickedObj.tag == "XQ")
                {
                    Debug.Log("点击了星琼");
                    clickedObj.GetComponent<XQ>().GetXQ();
                }
            }
        }
    }



    // 全局检测鼠标点击2D物体
    public bool TryGetMouseClickedObject(out GameObject clickedObj)//这个参数是一个输出参数，方法会将点击的对象赋值给这个参数
    {
        clickedObj = null;
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

        if (hit)
        {
            clickedObj = hit.transform.gameObject;
            return true;
        }
        return false;
    }
}
