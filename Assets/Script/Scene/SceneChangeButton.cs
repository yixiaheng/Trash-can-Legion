using UnityEngine;

public class SceneChangeButton : MonoBehaviour
{
    [Header("是否需要加载界面")]
    public bool needLoad = true;
    [Header("直接加载场景")]
    public string sceneName; // 直接加载的场景名称
    [Header("重新加载本场景")]
    public bool isCurrentScene;
    [Header("关卡进度场景")]
    public bool GameProcess;

    private string currentSceneName; // 当前场景名称,用于重新加载场景和判断是哪个场景

    public void ChangeScene()
    {
        
        if (GameProcess)//关卡进度场景
        {
            Debug.Log($"准备进入关卡: {SceneChange.instance.GameProcessScene}");
            sceneName = SceneChange.instance.GameProcessScene;
            
        }
        else if (isCurrentScene)
        {
            sceneName = SceneChange.instance.currentScene;
        }
        SceneChange.instance.currentScene = sceneName; // 更新当前场景记录
        SceneChange.instance.SceneSwitch(sceneName, needLoad);
        Time.timeScale = 1; // 确保时间恢复正常
    }
}