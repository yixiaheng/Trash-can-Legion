using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections;


public class MouseManager : MonoBehaviour
{
    public static MouseManager instance;

    public Tilemap tilemap;

    private PlayerInput playerInput;
    public GameObject @object;
    public Card card;
    private bool MouseBind;//鼠标上是否绑定了对象

    [Header("广播")]
    public IntEventSO XQChange;

    [Header("监听")]
    public VoidEventSO OnMouseClick;
    public VoidEventSO GameSceneLoadEventSO;
    
    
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
    
    private void OnEnable()
    {
        playerInput.Enable();
        playerInput.Mouse.LeftButton.performed += OnClickMouseLeft;
        playerInput.Mouse.RightButton.performed += OnClickMouseRight;

        OnMouseClick.OnEventRaised += MouseClick;
        
    }
    private void OnDisable()
    {
        playerInput.Disable();
        playerInput.Mouse.LeftButton.performed -= OnClickMouseLeft;
        playerInput.Mouse.RightButton.performed -= OnClickMouseRight;

        OnMouseClick.OnEventRaised -= MouseClick;
        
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
        if(@object == null)
        {
            Debug.Log("对象没有成功绑定");
            return;
        }

        var mouse = Mouse.current;
        Vector2 screenPosition = mouse.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0f));
        worldPos.z = 0;
        @object.transform.position = worldPos;
    }

    private void OnClickMouseRight(InputAction.CallbackContext context)
    {
        if (MouseBind == false) return;
        if (@object == null) return;

        card.object_pool.Release(@object);
        MouseBind = false;
        @object = null;
    }

    private void OnClickMouseLeft(InputAction.CallbackContext context)
    {
        
        

        //如果当前鼠标有对象绑定
        if (MouseBind == true && @object != null && card.perfabType == PerfabType.Plant)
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
                    XQChange.RaiseEvent(-card.needXQ);

                    //把card的冷却更新
                    card.joinCooling = true;
                    card.coolingTimer = card.cooling;
                    card.cardType_1 = CardType_1.Loading;


                    //获取格子大小，坐标
                    Vector3 size = tilemap.layoutGrid.cellSize;
                    Vector3 center = tilemap.GetCellCenterWorld(cellPosition);//网格坐标转变成标准世界坐标
                    Vector3 objectPosition = center + new Vector3(0f, size.y * 0.3f, 0f);

                    //位置放置，不在绑定鼠标，绑定的对象为努力了，把对象的isPlaced设置为true
                    //并且让对象自身存储它的位置 
                    @object.transform.position = objectPosition;
                    MouseBind = false;

                    var object_Comp = @object.GetComponent<Plant>();
                    if (object_Comp != null)
                    {
                        object_Comp.BePlaced();
                        object_Comp.startPlay = true;
                        // store indices consistent with arr[y, x]
                        object_Comp.x = x;
                        object_Comp.y = y;
                        object_Comp.rowIndex = y;
                    }
                    @object = null;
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
        else if (MouseBind == true && @object != null && card.perfabType == PerfabType.TB)
        {
            var mouse = Mouse.current;
            Vector2 screenPosition = mouse.position.ReadValue();//鼠标在屏幕的坐标
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0f));//鼠标对应的世界坐标

            Vector3Int cellPosition = tilemap.WorldToCell(worldPosition);//世界坐标对应的cell网格坐标

            // arr is [row, col] => [y, x] with size [5,10]
            int x = cellPosition.x + 5;
            int y = cellPosition.y + 3;
            Debug.Log("放置的格子是：" + $"({x}, {y})");
            if (x == 9 && y >= 0 && y < 5)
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
               
                XQChange.RaiseEvent(-card.needXQ);

                //把card的冷却更新
                card.joinCooling = true;
                card.coolingTimer = card.cooling;
                card.cardType_1 = CardType_1.Loading;

                //x选择，鼠标点击的位置，y选择正常刷出僵尸的y坐标
                @object.transform.position = new Vector3(worldPosition.x, TBSpawner.instance.trailBlazerPositions[4 - y].y, 0f);
                MouseBind = false;

                var object_Comp = @object.GetComponent<TrailBlazer>();
                if (object_Comp != null)
                {
                    object_Comp.Init(y);
                    object_Comp.BePlaced();
                    // store indices consistent with arr[y, x]
                    object_Comp.rowIndex = y;
                }
                TBManager.instance.TBNumber++;
                TBModeManager.instance.Image.SetActive(false);
                @object = null;

            }
        }
        else
        {
            if (TryGetMouseClickedObject(out GameObject clickedObj))
            {
                if (clickedObj.tag == "XQ")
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
