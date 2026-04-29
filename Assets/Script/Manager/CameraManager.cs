using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    public Camera MyCamera;
    public Canvas canvas_1;
    public Canvas canvas_2;

    [Header("画面比例锁定")]
    public float targetAspect = 16f / 9f;      // 按你设计来，一般是 16:9

    [Header("监听")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO GameReadyOverEventSO;

    [Header("广播")]
    public VoidEventSO GameStartEventSO;
    public VoidEventSO GamePlayEventSO;

    [HideInInspector]
    public bool CameraMoveComplete;

    [Header("相机水平运动始末位置")]
    private float Start_x = -10.1000004f;
    private float End_x = 8.60999966f;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += SceneStart;
        GameSceneLoadEventSO.OnEventRaised += CameraMove;
        GameReadyOverEventSO.OnEventRaised += CameraMoveBack;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= SceneStart;
        GameSceneLoadEventSO.OnEventRaised -= CameraMove;
        GameReadyOverEventSO.OnEventRaised -= CameraMoveBack;
    }
    public void SceneStart()
    {
        MyCamera = Camera.main;
        canvas_1.worldCamera = MyCamera;
    }

    private void Update()
    {
        MyCamera = Camera.main;
        UpdateCameraViewport();
    }

    public void CameraMove()
    {
        if (SceneChange.instance.currentMode != Game_Mode.NormalGame)
        {
            return;
        }

        MyCamera = Camera.main;

        MyCamera.transform.position = new Vector3(Start_x, MyCamera.transform.position.y, MyCamera.transform.position.z);

        canvas_1.GetComponent<CanvasGroup>().interactable = false; //禁止交互
        canvas_2.GetComponent<CanvasGroup>().interactable = false; //禁止交互
        MyCamera.transform.DOMoveX(End_x, 3f)
            .SetLink(MyCamera.gameObject)
            .OnStart(() => { Debug.Log("相机开始移动"); })
            .SetUpdate(true)
            .SetEase(Ease.InOutQuad)
            .OnComplete(
                () =>
                {
                    { Debug.Log("相机移动完成"); }
                    CameraMoveComplete = true;
                    GameStartEventSO.RaiseEvent();
                }
            );
        Debug.Log("相机移动");
       
    }
    public void CameraMoveBack()
    {
        MyCamera = Camera.main;

        //MyCamera.transform.position = new Vector3(End_x, MyCamera.transform.position.y, MyCamera.transform.position.z);
        canvas_1.GetComponent<CanvasGroup>().interactable = false; //禁止交互
        canvas_2.GetComponent<CanvasGroup>().interactable = false; //禁止交互
        MyCamera.transform.DOMoveX(-3.0f, 3f)
            .SetLink(MyCamera.gameObject)
            .OnStart(() => { Debug.Log("相机开始移动"); })
            .SetUpdate(true)
            .SetEase(Ease.InOutQuad)
            .OnComplete(
                () =>
                {
                    { Debug.Log("相机移动完成"); }
                    CameraMoveComplete = true;
                    GamePlayEventSO.RaiseEvent();
                }
            );
        Debug.Log("相机移动");
        
    }

    private void UpdateCameraViewport()
    {
        Camera cam = MyCamera;
        if (cam == null) return;

        // 当前屏幕的宽高比
        float currentAspect = (float)Screen.width / Screen.height;

        if (currentAspect > targetAspect)
        {
            // 屏幕比目标更宽 → 左右留黑边，画面居中
            float scaleHeight = targetAspect / currentAspect;
            cam.rect = new Rect((1f - scaleHeight) / 2f, 0, scaleHeight, 1f);
        }
        else
        {
            // 屏幕比目标更高 → 上下留黑边，画面居中
            float scaleWidth = currentAspect / targetAspect;
            cam.rect = new Rect(0, (1f - scaleWidth) / 2f, 1f, scaleWidth);
        }
    }
}
