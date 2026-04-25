using UnityEngine;
using DG.Tweening;

public class XQ : MonoBehaviour
{
    [SerializeField] private float lifeTime = 2.5f;
    private float timer;

    private int xqValue = 25;
    //public GameObject recyclingPoint;
    public Vector3 position;
    private bool isPickedUp;

    [Header("广播")]
    public IntEventSO XQChange;

    [Header("音效")]
    public AudioDefination isClick;
    public void GetXQ()
    {
        if(isPickedUp)
            return;

        //把recyclingPoint的这个UI,坐标转换成屏幕坐标，再变成世界坐标
        // Vector3 screenPosition = Camera.main.WorldToScreenPoint(recyclingPoint.transform.position);
        // Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        transform.DOMove(position, 1f).OnComplete(() =>
        {
            XingQiongManager.Instance.XQPool.Release(this.gameObject);
        });

        XQChange.RaiseEvent(xqValue);
        
        isPickedUp = true;

        isClick.PlayAudioClip();
    }

    public void ResetState()
    {
        isPickedUp = false;
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        if (isPickedUp) return;

        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            GetXQ();
        }
    }

}
