using UnityEngine;



public class DataManager : MonoBehaviour
{
    public static DataManager instance;

    [HideInInspector]
    public string levelKey = "levelNum";
   
    public int level;//闯到了哪一关

    [Header("监听")]
    public VoidEventSO GameWinEventSO;


    private void Awake()
    {
        
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); //切换场景时不销毁
        }
        else      
        {
            Destroy(gameObject);
        }

        Load();
    }
    private void OnEnable()
    {
        GameWinEventSO.OnEventRaised += GameWin;
    }
    private void OnDisable()
    {
        GameWinEventSO.OnEventRaised -= GameWin;
    }

    public void Save(int Level)
    {
        level = Level;
        PlayerPrefs.SetInt(levelKey, level);

        PlayerPrefs.Save();
    }
    public int Load()
    {
        level = PlayerPrefs.GetInt(levelKey, 1);
        return level;
    }

    private void GameWin()
    {
        //如果正在进行的关卡是当前记录的关卡，才更新记录到下一关
        if (SceneChange.instance.currentlevel == level)
        Save(level + 1);
    }

}
