using UnityEngine;

public class Caster : MonoBehaviour, IAttack
{
    [SerializeField]
    private float damage;

    [HideInInspector]
    public CasterManager manager;
    
    public float velocity;

    [HideInInspector]
    public Rigidbody2D rb;

    private bool hadAttack;
    private Animator anim;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    public void SetStart()
    {
        hadAttack = false;
        anim.SetBool("attack", false);
    }

    private void Start()
    {
        rb.linearVelocity = new Vector3(velocity, 0, 0);
    }

    private void Update()
    {
        if(transform.position.x > 19.0)
        {
            if (manager == null)
            {
                Debug.Log("子弹未绑定manager");
                return;
            }
            manager.CasterPool.Release(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hadAttack) return;
        if (collision.gameObject.CompareTag("Trailblazer"))
        {
            IInjured target = collision.gameObject.GetComponent<IInjured>();

            PerformAttack(target);

            Debug.Log("子弹打中了敌方");

            if (manager == null)
            {
                Debug.Log("子弹未绑定manager");
                return;
            }
            hadAttack = true;

            rb.linearVelocity = new Vector3(0, 0, 0);

            anim.SetBool("attack", true);
        }
    }

    public void PerformAttack(IInjured target)
    {
        if (target == null)
            return;
        target.TakeDamage(damage);
    }
    public void CasterRelease()
    {
        manager.CasterPool.Release(this.gameObject);
    }
}
