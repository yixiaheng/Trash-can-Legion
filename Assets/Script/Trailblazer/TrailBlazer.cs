using UnityEngine;
using System.Collections;
using UnityEngine.Pool;

public enum ZombieState
{
    Spawning, 
    Walking,
    Attacking,
    Dying
}

public class TrailBlazer : MonoBehaviour , IAttack, IInjured, Row
{


    [Header("基本属性")]
    [SerializeField] protected float MaxHealth;
    [SerializeField] protected float health = 100f;
    [SerializeField] protected float attackInterval = 1f;
    [SerializeField] protected float moveSpeed = 1f;
    [SerializeField] protected float attackDamage = 10;
    protected Collider2D coll;
    protected float attackTimer = 0f;

    protected bool isDead = false;

    protected Animator anim;

    [HideInInspector]
    public IInjured targetPlant;

    public ZombieState currentState;

    public int rowIndex { set; get; }
    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();
        coll.enabled = true;
    }

    protected virtual void Start()
    {
        //currentState = ZombieState.Spawning;
        //anim.enabled = false;
    }

    protected virtual void Update()
    {
        switch (currentState)
        {
            case ZombieState.Spawning:
                // 在生成状态下不执行任何操作
                break;
            case ZombieState.Walking:
                WalkingUpdate();
                break;
            case ZombieState.Attacking:
                AttackingUpdate();
                break;
            case ZombieState.Dying:
                DyingUpdate();
                break;
        }
    }
    //负责初始化
    public virtual void Init(int line)
    {
        health = MaxHealth;
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();
        coll.enabled = true;
        currentState = ZombieState.Spawning;
        isDead = false;
        anim.SetBool("Attack", false);
        anim.SetBool("Dead", false);
        anim.SetBool("hurt", false);
        rowIndex = line;
    }

    protected virtual void WalkingUpdate()
    {
        // 向左移动
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
        
    }

    protected virtual void AttackingUpdate()
    {
        // 攻击逻辑占位
        // 可以在这里实现攻击动画和伤害逻辑
        attackTimer += Time.deltaTime;
        if (attackTimer > attackInterval  && targetPlant != null)
        {
            //每秒攻击一次
            PerformAttack(targetPlant);
            attackTimer = 0f;
        }
    }

    protected virtual void DyingUpdate()
    {
        // 死亡逻辑占位
    }

    public virtual bool TakeDamage(float damage)
    {
        if (isDead) return true;
        anim.SetBool("hurt", true);
        Debug.Log($"Zombie took {damage} damage");
        health -= damage;
        if (health <= 0)
        {
            Die();
            return true;
        }

        return false;
    }

    public void Die()
    {
        Debug.Log("Zombie died");
        isDead = true;
        currentState = ZombieState.Dying;
        // 可以在这里触发死亡动画和销毁逻辑
        coll.enabled = false;
        anim.SetBool("Dead", true);


        StartCoroutine(ReleaseTB());

    }

    protected IEnumerator ReleaseTB()
    {
        yield return new WaitForSeconds(2f); //等待1秒钟，确保死亡动画播放完毕
        var pool = TBManager.instance.GetPool(this.gameObject);

        if (pool != null)
        {
            pool.Release(this.gameObject);
        }
        TBManager.instance.TBNumber--;
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (currentState == ZombieState.Spawning) return; // 如果还在生成中，则不进行碰撞检测
        if (currentState == ZombieState.Attacking) return;

        if (collision.gameObject.CompareTag("Plant"))
        {

            //如果这个植物还没有被放置好，就不攻击它
            if (collision.gameObject.GetComponent<Plant>().isPlaced == false)
                return;

            currentState = ZombieState.Attacking;
            targetPlant = collision.gameObject.GetComponent<IInjured>();
            anim.SetBool("Attack", true);
        }
    }

    public void BePlaced()
    {
        currentState = ZombieState.Walking;
    }

    public void PerformAttack(IInjured target)
    {
        bool targetDead = target.TakeDamage(attackDamage);
        
        if(targetDead)
        {
            currentState = ZombieState.Walking;
            anim.SetBool("Attack", false);

        }
    }

  
}
