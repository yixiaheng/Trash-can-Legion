using UnityEngine;
using System.Collections.Generic;
public class Dr_Ratio : Plant, IAttack
{
    public Collider2D attackColl;
    public GameObject specialEffects;
    public float attackDamage = 200f;
    private Animator anim;
    private bool Attack;

    private List<IInjured> TBList;

    public AudioDefination AttackAudio_1;
    public AudioDefination AttackAudio_2;


    private void Awake()
    {

    }
    public override void SetStart()
    {
        base.SetStart();
        attackColl = GetComponent<Collider2D>();
        attackColl.enabled = false;
        specialEffects.SetActive(false);
        anim = GetComponent<Animator>();
        Attack = false;
        TBList = new List<IInjured>();
        TBList.Clear();
    }
    protected override void Update()
    {
        base.Update();
        
        if(isPlaced == false) return;
        if(startPlay == false) return;

        //base中判断是否被放置，放置之后立刻攻击
        if (Attack == false)
        {
            Debug.Log("攻击");
            anim.SetBool("Attack", true);
            
        }
            
    }

    public void PlayAttack()
    {
        int i = Random.Range(1, 2);
        switch (i)
        {
            case 1:
                AttackAudio_1.PlayAudioClip();
                break;
            case 2:
                AttackAudio_2.PlayAudioClip();
                break;
        }
    }

    protected void StartAttack()
    {
        
        Debug.Log("开始攻击");
        attackColl.enabled = true;
        specialEffects.SetActive(true);

        Attack = true;

        Invoke(nameof(AttackAll), 0.5f);    

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(Attack == false) return;
        
        if (collision.CompareTag("Trailblazer"))
        {
            Debug.Log("检测到僵尸");
            var target = collision.GetComponentInParent<IInjured>();
            
            if (target != null)
            {
                if (!TBList.Contains(target))
                {
                    TBList.Add(target);
                }

                
            }
        }
    }
    private void AttackAll()
    {
        foreach (IInjured tb in TBList) 
        {
            PerformAttack(tb);
        }
    }

    protected void StopAttack()
    {
        Debug.Log("停止攻击");
        //anim.SetBool("Attack", true);
        isDead = false;
        Attack = false;
    }

    public void PerformAttack(IInjured target)
    {
        target.TakeDamage(attackDamage);
        Debug.Log("Dr_Ratio造成一次伤害");
    }
    protected override void Die()
    {
        base.Die();
        Debug.Log("一个Dr_Ratio被回收");
    }
}
