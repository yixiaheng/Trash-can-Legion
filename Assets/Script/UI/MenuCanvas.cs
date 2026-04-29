using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
public class MenuCanvas : MonoBehaviour
{
    public static MenuCanvas instance;

    public TextMeshProUGUI GameProcessText;

    public VoidEventSO MenuSceneLoadEventSO;

    public GameObject CustomsChoosd;

    public GameObject Settings;
    public Slider BGMSlider;
    public Slider FXSlider;
    private List<GameObject> currentButtons = new List<GameObject>();

    public List<GameObject> originalButtons = new List<GameObject>();

    private List<Vector2> buttonPositions = new List<Vector2>();

   
   
    private int buttonNum;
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
    }
    private void Start()
    {
        MenuSceneLoad();
    }
    private void OnEnable()
    {
        MenuSceneLoadEventSO.OnEventRaised += MenuSceneLoad;
    }
    private void OnDisable()
    {
        MenuSceneLoadEventSO.OnEventRaised -= MenuSceneLoad;
    }

    private void MenuSceneLoad()
    {
        CustomsChoosd.SetActive(false);
        Settings.SetActive(false);
        buttonNum = originalButtons.Count;
        foreach (var button in originalButtons)
        {
            buttonPositions.Add(button.GetComponent<RectTransform>().anchoredPosition);
            currentButtons.Add(button);
        }

        MixerAudio.instance.mixer.GetFloat("BGM_Volume", out float BGMVolume);
        BGMSlider.value = Mathf.Pow(10, BGMVolume / 20);

        MixerAudio.instance.mixer.GetFloat("FX_Volume", out float FXVolume);
        FXSlider.value = Mathf.Pow(10, FXVolume / 20);

        BGMSlider.onValueChanged.AddListener(MixerAudio.instance.SetBGMVolume);


        FXSlider.onValueChanged.AddListener(MixerAudio.instance.SetFXVolume);
    }


    //按钮
    public void OnCustomsChoosed()
    {
        CustomsChoosd.SetActive(true);
    }
    public void OnCustomsUnChoosed()
    {
        CustomsChoosd.SetActive(false);
    }

    public void GameButtonMoveRight()
    {
        currentButtons[buttonNum -1].GetComponent<RectTransform>().position = buttonPositions[0];
        for (int i = 0; i < buttonNum-1; i++)
        {
            var rect = currentButtons[i].GetComponent<RectTransform>();
            rect.DOAnchorPos(buttonPositions[i + 1], 0.3f);
        }
        currentButtons.Insert(0, currentButtons[buttonNum - 1]);
        currentButtons.RemoveAt(buttonNum);
    }

    public void GameButtonMoveLeft()
    {
        currentButtons[0].GetComponent<RectTransform>().position = buttonPositions[buttonNum - 1];
        for (int i = 1; i < buttonNum-1; i++)
        {
            var rect = currentButtons[i].GetComponent<RectTransform>();
            rect.DOAnchorPos(buttonPositions[i - 1], 0.3f);
        }
        currentButtons.Add(currentButtons[0]);
        currentButtons.RemoveAt(0);
    }

    public void OpenSettings()
    {
        Settings.SetActive(true);
    }
    public void CloseSettings()
    {
        Settings.SetActive(false);
    }
}
