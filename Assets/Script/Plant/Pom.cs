using DG.Tweening;
using UnityEngine;

public class Pom : Plant , IInjured
{
    [SerializeField]
    private float productionTime;// s秒产生一次阳光
    //Animation
    [SerializeField]
    private float MaxHealth;

    private Animator anim;

    public float currentHealth;

    private float timer;

    

    [Header("音频资源")]
    public AudioDefination StartAudio_1;
    public AudioDefination StartAudio_2;
    public AudioDefination product_Audio;

    private void OnEnable()
    {
        GamePlayEventSO.OnEventRaised += GamePlay;
    }
    private void OnDisable()
    {
        GamePlayEventSO.OnEventRaised -= GamePlay;
    }

    private void Awake()
    {
        
    }
    public override void SetStart()
    {
        base.SetStart();

        timer = 0;

        
        MaxHealth = card.health;

        anim = GetComponent<Animator>();

        currentHealth = MaxHealth;

        startPlay = false;

    }
    private void Start()
    {
        timer = 0;
        if (card == null)
        {
            Debug.LogError("Pom's card is not assigned!");
            
            
            return;
        }

    }
    protected override void Update()
    {
        base.Update();
        if(startPlay == false) return;

        if (isPlaced == false) return;

        timer += Time.deltaTime;
        if (timer >= productionTime)
        {
            ProduceSun();
            timer = 0;
        }
        else
        {
            Idle();
        }
    }
    public void GamePlay()
    {
        timer = 0;
        startPlay = true;
    }

    public override void BePlaced()
    {
        base.BePlaced();

        if(startPlay == false) return;

        int i = Random.Range(1, 3);

        switch (i)
        {
            case 1:
                StartAudio_1.PlayAudioClip();
                break;
            case 2:
                StartAudio_2.PlayAudioClip();
                break;
        }
    }
   
    private void Idle()
    {
        
    }

    private void ProduceSun()
    {
        if(SceneChange.instance.currentMode == Game_Mode.TrailBlazerGame) return;

        Debug.Log("Pom produced sun.");

        anim.SetBool("product", true);
        GameObject xq = XingQiongManager.Instance.XQPool.Get();
        xq.transform.position = transform.position;
        int dir = Random.Range(0, 2) == 0 ? -1 : 1; // 随机选择左或右
        Vector3 targetPos = transform.position + new Vector3(dir * 1f, -1f, 0); // 目标位置，稍微偏移
        xq.transform.DOMove(targetPos, 1f)
            .SetEase(Ease.OutQuad);
        product_Audio.PlayAudioClip();
    }

    

    public bool TakeDamage(float amount)
    {
        if (isPlaced == false) return true;

        if(isDead) return true;
        currentHealth -= amount;
        Debug.Log($"Pom took {amount} damage, current health: {currentHealth}");
        if (currentHealth < 0)
        {
            Die();
            //返回：死了
            return true;
        }
        //返回：没死
        return false;

        
    }

    protected override void Die()
    {
        base.Die();
        Debug.Log("一个Pom被回收");

    }
}
