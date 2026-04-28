using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class TBModeManager : MonoBehaviour
{
    public static TBModeManager instance;

    public VoidEventSO GamePlayEventSO;
    public TextMeshProUGUI CountDown;
    public TextMeshProUGUI XQText;
    public GameObject Image;

    private Sequence _seq;
    private EventSystem _es;
    private int _token; // 防止重复启动导致串号

    [Range(200,1000)]
    public int StartXQ;

    public void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (CountDown == null)
        {
            Debug.LogError("[TB] CountDown 未绑定");
            return;
        }

        Image.SetActive(false);

        _es = EventSystem.current;
        Debug.Log($"[TB] Start: EventSystem.current = {(_es ? _es.name : "NULL")}");

        if (_es != null) _es.enabled = false;

        StartCountDown_Debug();
    }

    private void StartCountDown_Debug()
    {
        _token++;
        int t = _token;

        // 杀掉旧的
        _seq?.Kill();
        CountDown.DOKill();

        Debug.Log($"[TB] (token={t}) 开始倒计时。active={CountDown.gameObject.activeInHierarchy}");

        _seq = DOTween.Sequence()
            .SetUpdate(true)
            .SetAutoKill(true);

        _seq.OnKill(() =>
        {
            Debug.LogError($"[TB] (token={t}) Sequence 被 Kill！" +
                           $" TMP.active={SafeActive(CountDown)}" +
                           $" ES.current={(EventSystem.current ? EventSystem.current.name : "NULL")}");
        });

        _seq.OnComplete(() =>
        {
            Debug.Log($"[TB] (token={t}) Sequence Complete");
        });

        // Step 3
        _seq.AppendCallback(() => StepLog(t, "Show 3"));
        _seq.AppendCallback(() => SetNumber("3"));
        _seq.Append(CountDown.DOFade(0f, 0.9f).OnKill(() => Debug.LogError($"[TB] (token={t}) Fade(3) 被 Kill")));

        // Step 2
        _seq.AppendCallback(() => StepLog(t, "Show 2"));
        _seq.AppendCallback(() => SetNumber("2"));
        _seq.Append(CountDown.DOFade(0f, 0.7f).OnKill(() => Debug.LogError($"[TB] (token={t}) Fade(2) 被 Kill")));

        // Step 1
        _seq.AppendCallback(() => StepLog(t, "Show 1"));
        _seq.AppendCallback(() => SetNumber("1"));
        _seq.Append(CountDown.DOFade(0f, 0.5f).OnKill(() => Debug.LogError($"[TB] (token={t}) Fade(1) 被 Kill")));

        // End
        _seq.AppendCallback(() =>
        {
            StepLog(t, "End");
            CountDown.text = "";

            // 关键：不要只依赖 current，优先用缓存的 _es
            if (_es != null)
            {
                _es.enabled = true;
                Debug.Log($"[TB] (token={t}) 已恢复 EventSystem({_es.name}).enabled=true");
            }
            else if (EventSystem.current != null)
            {
                EventSystem.current.enabled = true;
                Debug.Log($"[TB] (token={t}) 已恢复 EventSystem.current({EventSystem.current.name}).enabled=true");
            }
            else
            {
                Debug.LogError($"[TB] (token={t}) 结束时 EventSystem 仍然不存在！");
            }

            StartPlayGame();
        });
    }

    private void SetNumber(string n)
    {
        // 每次开始前强制 alpha=1，避免 DOFade(2,...) 这类异常
        CountDown.text = n;
        var c = CountDown.color;
        c.a = 1f;
        CountDown.color = c;
    }

    private void StepLog(int token, string step)
    {
        Debug.Log($"[TB] (token={token}) step={step} | " +
                  $"TMP.active={SafeActive(CountDown)} " +
                  $"TMP.alpha={(CountDown ? CountDown.color.a : -1)} " +
                  $"ES.current={(EventSystem.current ? EventSystem.current.name : "NULL")} " +
                  $"ES.enabled={(EventSystem.current ? EventSystem.current.enabled : false)}");
    }

    private bool SafeActive(Object o)
    {
        if (o == null) return false;
        var c = o as Component;
        return c != null && c.gameObject.activeInHierarchy;
    }

    public void StartPlayGame()
    {
        Debug.Log("[TB] StartPlayGame() RaiseEvent");
        GamePlayEventSO.RaiseEvent();
    }

    private void OnDestroy()
    {
        _seq?.Kill();
    }
}