using UnityEngine;
using System.Collections;

public class Bronya : Plant , IInjured
{
    [SerializeField]
    private float MaxHealth;
    private float currentHealth;

    [SerializeField]
    private LayerMask attackLayer;

    //攻击间隔时间
    [SerializeField]
    private float attackInterval = 1f;
    private float timer = 0f;

    [SerializeField]
    private Vector2 endLine;//线段检测的末端
    public float endLine_x = 19.0f;
    [SerializeField]
    private Vector3 casterPosition;//子弹发射的相对位置

    private Animator anim;

    private bool isAttacking;

    [Header("音乐")]
    public AudioDefination StartAudio_1;
    public AudioDefination StartAudio_2;
    public AudioDefination StartAudio_3;
    public AudioDefination AttackAudio_1;
    public AudioDefination AttackAudio_2;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        
    }
    public override void SetStart()
    {
        base.SetStart();
        anim.SetBool("Attack", false);
        anim.SetBool("hurt", false);
        timer = 0;

        MaxHealth = card.health;
        currentHealth = MaxHealth;
    }
    private void Start()
    {
        anim.SetBool("Attack", false);
        timer = 0;

        if(card == null)
        {
            Debug.LogError("Bronya's card is not assigned");
        }
        currentHealth = MaxHealth;
    }
    protected override void Update()
    {
        if(isPlaced == false) return;

        endLine = new Vector2(endLine_x, transform.position.y);
        RayCast();

        if (isAttacking)
        {
            timer += Time.deltaTime;
            if (timer >= attackInterval)
            {

                anim.SetBool("Attack", true);
                timer = 0;

            }
        }
        else
        {
            Idle();
            timer = 0;
        }
       
    }

    protected void Attack()
    {
        // 通用死亡/销毁阻断
        if (this == null || gameObject == null || isDead) return;


        var casterManager = card.GetComponent<CasterManager>();
        GameObject caster = casterManager.CasterPool.Get();
        caster.GetComponent<Caster>().SetStart();
        caster.transform.position = transform.position + casterPosition;
        Caster caster_ = caster.GetComponent<Caster>();
        caster_.rb.linearVelocity = new Vector3(caster_.velocity, 0, 0);
        
        AttackAudio_1.PlayAudioClip();
        StartCoroutine(Attack_Clip());
        
    }
    private IEnumerator Attack_Clip()
    {
        AttackAudio_1.PlayAudioClip();
        yield return new WaitForSeconds(0.348f);
        AttackAudio_2.PlayAudioClip();
    }

    protected void Idle()
    {

    }
    public override void BePlaced()
    {
        base.BePlaced();
        int i = Random.Range(1, 3);
        switch (i)
        {
            case 1:
                StartAudio_1.PlayAudioClip();
                break;
            case 2:
                StartAudio_2.PlayAudioClip(); 
                break;
            case 3:
                StartAudio_3.PlayAudioClip(); 
                break;
        }

    }
    public bool TakeDamage(float amount)
    {
        if (isDead) return true;

        anim.SetBool("hurt", true);
        currentHealth -= amount;
        if (currentHealth <= 0)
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
        Debug.Log("一个Bronya被回收");
    }

    private void RayCast()
    {
        Vector2 origin = transform.position;
        //Vector2 direct = Vector2.right;

        RaycastHit2D hit = Physics2D.Linecast(origin, endLine, attackLayer);
        if (hit)
        {
            
            if (hit.transform.root.CompareTag("Trailblazer"))
            {
                //Debug.Log("AAA");
                isAttacking = true;
            }
        }
        else
        {
            isAttacking = false;
            //Debug.Log("检测到的对象不是Trailblazer");
        }

    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, endLine);

        Gizmos.DrawSphere(transform.position + casterPosition, 0.05f);
    }

   
}
