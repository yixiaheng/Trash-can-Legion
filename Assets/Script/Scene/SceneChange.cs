using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public enum Game_Mode
{
    NormalGame,
    TrailBlazerGame
}

public class SceneChange : MonoBehaviour
{
    public static SceneChange instance;

    
    public List<Game_Mode> Modes = new List<Game_Mode>(); //游戏模式
    public Game_Mode currentMode; //当前游戏模式


    [Header("加载界面配置")]
    public GameObject loadingPanel; //加载界面
    public Animator LoadingAnim;
    [Header("游戏关卡配置")]
    public Canvas canvas_1;
    public Canvas canvas_2;
    //[Header("卡牌绑定")]
    //public Card[] cards;

    [Header("广播")]
    public VoidEventSO GameSceneLoadEventSO;
    public VoidEventSO MenuSceneLoadEventSO;
    public VoidEventSO GameStartLoadingEventSO;
    public VoidEventSO SceneOverEventSO;
    
    [HideInInspector]
    public string currentScene;
    [Header("关卡进度")]
    public TextMeshProUGUI GameProcessText;//数字显示
    public string GameProcessScene;//游戏进度场景名称，例如 "Game_5"
    public bool restartLevel;//重置关卡进度
    private int GameProcessLevel;//当前关卡进度，例如 5
    [HideInInspector]
    public int currentlevel;

    private bool isSwitching;

    private void Awake()
    {
        currentScene = SceneManager.GetActiveScene().name; //获取当前场景名称
  

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); //切换场景时不销毁
            loadingPanel.SetActive(false); //初始时隐藏加载界面
        }
        else
        {
            Destroy(gameObject);
        }

        
    }
    private void Start()
    {
        OnSceneChanged(); //根据当前场景的不同，切换UI界面

        //当前关卡进度场景名称
        GameProcessLevel = DataManager.instance.Load();
        GameProcessScene = "Game_" + GameProcessLevel;

        GameProcessText.text = GameProcessLevel.ToString();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
            return;
        if (DataManager.instance == null)
            return;

        if (restartLevel)
        {
            GameProcessLevel = 1;
            DataManager.instance.Save(GameProcessLevel);
            //DataManager只有在游戏开始之后才会被实例化
            restartLevel = false;
        }
        else
        {
            GameProcessLevel = DataManager.instance.Load();
            GameProcessScene = "Game_" + GameProcessLevel;
        }
    }

    public void SceneSwitch(string sceneName, bool needLoad)
    {
        if (isSwitching) return;
        isSwitching = true;

        //在变场景之前进行最后工作
        //SceneEnd();
        StartCoroutine(SceneWaitLoad(sceneName, needLoad));
    }

    private IEnumerator SceneWaitLoad(string sceneName, bool needLoad)
    {
        // 防止上一局暂停后 Time.timeScale = 0 导致加载流程卡住
        Time.timeScale = 1f;

        //在开头处进行加载界面的显示；
        loadingPanel.SetActive(true);
        LoadingAnim.SetTrigger("SceneLoading"); //播放加载动画

        DG.Tweening.DOTween.KillAll();
        SceneOverEventSO.RaiseEvent(); //广播场景结束事件   

        yield return new WaitForSecondsRealtime(0.1f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false; //禁止场景自动切换

        if (needLoad)
        {
            GameStartLoadingEventSO.RaiseEvent(); //广播开始加载事件
            float timer = 0;
            while (timer < 3f || operation.progress < 0.9f)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
        }
        //根据当前场景的不同，切换UI界面
        operation.allowSceneActivation = true; //允许场景切换

        while (!operation.isDone)
        {
            yield return null;
        }
        
        currentScene = SceneManager.GetActiveScene().name;
        
        OnSceneChanged();

        LoadingAnim.SetTrigger("SceneLoading"); //播放加载完成动画
        loadingPanel.SetActive(false); //切换完成后隐藏加载界面

        isSwitching = false;
    }

    private void OnSceneChanged()
    {
        if (currentScene == "Menu")
        {
            MenuSceneLoadEventSO.RaiseEvent(); //广播菜单场景加载事件
                                               
            GameProcessText = MenuCanvas.instance.GameProcessText;
            GameProcessLevel = DataManager.instance.Load();
            GameProcessScene = "Game_" + GameProcessLevel;
            GameProcessText.text = GameProcessLevel.ToString();
            Debug.Log("进入菜单场景，开始");
        }
        else if(currentScene.StartsWith("Game_"))
        {
            // 例子：GameProcessScene = "Game_5"
            string text = currentScene; // 当前场景名称，例如 "Game_5"

            // 只提取下划线 _ 后面的数字
            string numberText = text.Split('_')[1];

            // 转成 int 数字
            currentlevel = int.Parse(numberText);

            //当前的游戏模式是什么？决定是否进行一系列操作
            currentMode = Modes[currentlevel-1];
            

            GameSceneLoadEventSO.RaiseEvent(); //广播游戏场景加载事件

            //XingQiongManager.Instance.SetStartXQ(100);

        }
    }

   
    //private void SceneEnd()
    //{
    //    foreach (var card in cards)
    //    {
    //        card.SceneChangeEnd();
    //    }
    //    Debug.Log("离开游戏场景，开始清理");
    //}


}
