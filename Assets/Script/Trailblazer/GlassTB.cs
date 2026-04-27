using UnityEngine;

// 戴眼镜僵尸：继承基础僵尸，保留原有走路/攻击/死亡逻辑，新增“掉眼镜”逻辑
public class GlassTB : TrailBlazer
{
    
    [Header("眼镜僵尸参数")]
    [SerializeField, Range(0f, 1f)]
    private float glassesBreakHpPercent = 0.5f; // 血量 <= 50% 时掉眼镜

    private bool glassesBroken = false;

    // override Init：对象池复用时重置子类状态
    // 为什么这么写：
    // 父类只重置通用状态，子类自己的“眼镜是否掉落”也必须重置
    public override void Init(int line)
    {
        base.Init(line);

        glassesBroken = false;
    }

    public override bool TakeDamage(float damage)
    {
        bool dead = base.TakeDamage(damage);

        // 死了就不用再做掉眼镜逻辑；已掉过也不重复触发
        if (dead || glassesBroken) return dead;

        float hpPercent = health / MaxHealth;
        if (hpPercent <= glassesBreakHpPercent)
        {
            BreakGlasses();
        }

        return dead;
    }

    private void BreakGlasses()
    {
        glassesBroken = true;

       
        anim.SetTrigger("GlassLoss");

    }
}
