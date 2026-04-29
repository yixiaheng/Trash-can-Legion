using UnityEngine;

public class BrysonBaugus : Plant, IInjured
{
    [SerializeField]
    private float MaxHealth;

    private Animator anim;

    public float currentHealth;

    [Header("杰帕德到多少血量变脸色")]
    [SerializeField, Range(0f, 1f)]
    private float Broken = 0.5f;
  

    [Header("僵尸检测，有僵尸到来进入防御姿态")]
    public float X;
    public LayerMask checkLayer;

    [Header("音频资源")]
    public AudioDefination StartAudio_1;
    public AudioDefination StartAudio_2;
    public AudioDefination StartAudio_3;
    public AudioDefination StartAudio_4;
   
    private void Awake()
    {
        
    }
    public override void SetStart()
    {
        base.SetStart();

        MaxHealth = card.health;

        anim = GetComponent<Animator>();

        currentHealth = MaxHealth;

        anim.SetBool("haveTB", false);
        anim.SetBool("broken", false);
       
    }
    private void Start()
    {
        if (card == null)
        {
            Debug.LogError("BrysonBaugus's card is not assigned!");
            return;
        }
    }
    protected override void Update()
    {
        base.Update();

        if (isPlaced == false) return;

        RayCast();
        if (false)
        {

        }
        else
        {
            Idle();
        }
    }
    private void Idle()
    {

    }

    public bool TakeDamage(float amount)
    {
        if(isPlaced == false) return true;

        if (isDead) return true;

        currentHealth -= amount;
        anim.SetTrigger("hurt");
        Debug.Log($"BrsyonBaugus took {amount} damage, current health: {currentHealth}");
        if (currentHealth <= 0)
        {
            Die();
            return true;
        }
        else if (currentHealth / MaxHealth <= Broken)
        {
            ChangeFace();
        }

        return false;
        
    }
    private void ChangeFace()
    {
        anim.SetBool("broken", true);
        
    }
    protected override void Die()
    {
        base.Die();
        Debug.Log("一个BroysonBaugus被回收");
    }

    public override void BePlaced(bool isPlayerPlaced)
    {
        base.BePlaced(isPlayerPlaced);
        if (!isPlayerPlaced) return;

        int i = Random.Range(1, 4);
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
            case 4:
                StartAudio_4.PlayAudioClip();
                break;
        }

    }
    private void RayCast()
    {
        Vector2 origin = transform.position;
        
        Vector2 end = new Vector2(origin.x + X, origin.y);
        RaycastHit2D hit = Physics2D.Linecast(origin, end, checkLayer);
        if (hit)
        {

            if (hit.transform.root.CompareTag("Trailblazer"))
            {
                anim.SetBool("haveTB", true);
            }
        }
        else
        {
            anim.SetBool("haveTB", false);
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;

        Vector3 end = new Vector3(transform.position.x + X, transform.position.y, transform.position.z);
        Gizmos.DrawLine(transform.position, end);

        
    }
}
