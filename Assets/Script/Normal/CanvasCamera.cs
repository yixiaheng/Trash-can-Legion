using UnityEngine;

public class CanvasCamera : MonoBehaviour
{
    private Canvas canvas;
    public VoidEventSO GameSceneLoadEventSO;

    private void OnEnable()
    {
        GameSceneLoadEventSO.OnEventRaised += SetCamera;
    }
    private void OnDisable()
    {
        GameSceneLoadEventSO.OnEventRaised -= SetCamera;
    }
     private void Awake()
     {
        canvas = GetComponent<Canvas>();
        //if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
        //{
        //    canvas.worldCamera = Camera.main;
            
        //}
    }
    
     private void SetCamera()
     {
        Debug.Log("CanvasCamera: SetCamera called");
        
            canvas.worldCamera = Camera.main;
            Debug.Log("CanvasCamera: Camera set to " + canvas.worldCamera.name);
        
    }

}
