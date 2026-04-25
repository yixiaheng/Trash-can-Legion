using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //在编辑器中停止游戏
#else
        Application.Quit();
#endif

    }
}
