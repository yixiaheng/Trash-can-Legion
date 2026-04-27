using UnityEngine;

public class BucketLidTB : TrailBlazer
{
    [Header("盾牌")]
    [Tooltip("当前盾牌血量")]
    public float currentLidHp;

    [Tooltip("盾牌可以承受多少伤害")]
    public float LidHealth;
    [Tooltip("盾牌在多少血量破损")]
    public float LidBreakHealth;
    

    public override void Init(int line)
    {
        base.Init(line);
        anim.SetFloat("Bucketlid", 1);
        currentLidHp = LidHealth;
    }

    public override bool TakeDamage(float damage)
    {
        //完全重写
        if (isDead) return true;
        
        Debug.Log($"Zombie took {damage} damage");

        if (currentLidHp > 0)
        {
            currentLidHp -= damage;

            if(currentLidHp <= 0)
            {
                anim.SetFloat("Bucketlid", 0);
            }
            else if(currentLidHp <= LidBreakHealth)
            {
                anim.SetFloat("Bucketlid", 0.5f);
            }
        }
        else
        {
            health -= damage;
            anim.SetBool("hurt", true);
        }

        if (health <= 0)
        {
            Debug.Log("Zombie died");
            isDead = true;
            currentState = ZombieState.Dying;
            // 可以在这里触发死亡动画和销毁逻辑
            coll.enabled = false;
            anim.SetBool("Dead", true);


            StartCoroutine(ReleaseTB());

            return true;
        }

        return false;
    }
}
