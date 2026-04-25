using UnityEngine;
using UnityEditor;

// 告诉 Unity 这是为 SceneChangeButton 写的自定义编辑器
[CustomEditor(typeof(SceneChangeButton))]
[CanEditMultipleObjects]
public class SceneChangeButtonEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 获取目标脚本对象
        SceneChangeButton script = (SceneChangeButton)target;

        // 绘制默认的公有变量（如果你想完全手动控制，可以不写这句话）
        // 但为了方便，我们只对需要判断的变量做特殊处理

        
        script.needLoad = EditorGUILayout.Toggle("是否需要加载界面", script.needLoad);

        EditorGUILayout.Space(); // 加点间距

        script.isCurrentScene = EditorGUILayout.Toggle("重新加载本场景", script.isCurrentScene);
        script.GameProcess = EditorGUILayout.Toggle("关卡进度场景", script.GameProcess);

        if(script.GameProcess)
        {
            script.isCurrentScene = false; // 关卡进度场景不允许重新加载本场景
        }

        if (script.isCurrentScene)
        {
            script.GameProcess = false; // 重新加载本场景不允许是关卡进度场景
        }
        
        if(script.isCurrentScene == false && script.GameProcess == false)
        {
            script.sceneName = EditorGUILayout.TextField("场景名称", script.sceneName);
        }

        // 确保修改后的数据能被保存
        if (GUI.changed)
        {
            EditorUtility.SetDirty(script);
        }
    }
}