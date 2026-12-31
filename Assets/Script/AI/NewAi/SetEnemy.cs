using UnityEngine;

public class SetEnemy : AbstractEnemy
{
    [Header("Combat Settings")]
    [SerializeField] private MeleeHitBox meleeHitbox;
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private float skillCooldown = 2f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [Tooltip("0 = giu cach cu (attackRange - 1)")]
    [SerializeField] private float meleeRange = 0f;
    [Tooltip("0 = phep khong gay sat thuong")]
    [SerializeField] private float skillDamageMultiplier = 0f;

    private Transform player;
    private float lastAttackTime = -999f;
    private float lastSkillTime = -999f;
    private int skill1Count = 0;
    // public Animator skillAnimator;
    protected override void Awake()
    {
        base.Awake();
    }
    protected override void Start()
    {
        base.Start();
        player = GameObject.FindWithTag("Player")?.transform;
    }
    public override void Attack(Vector2 pos, float attackRange)
    {
        if (player == null) return;

        if (Time.time < lastAttackTime + attackCooldown) return;

        Stop();
        lastAttackTime = Time.time;

        float distance = Vector2.Distance(pos, player.position);
        if (distance < (meleeRange > 0f ? meleeRange : attackRange - 1f))
        {
            anim.SetTrigger("Attack2");
        }
        else
        {
            anim.SetTrigger("Attack");
            PlaySkillEffect(player.position);
        }
    }
    public override void PlaySkillEffect(Vector2 targetPos)
    {
        if (Time.time < lastSkillTime + skillCooldown) return;
        lastSkillTime = Time.time;

        if (projectilePrefab == null)
        {
            Debug.LogError("projectilePrefab is missing!");
            return;
        }

        GameObject skillFx = Instantiate(projectilePrefab, targetPos + new Vector2(0, 0.45f), Quaternion.identity);
        SkillEffect effect = skillFx.GetComponent<SkillEffect>();

        if (effect != null)
        {
            effect.target = player;
            effect.damageMultiplier = skillDamageMultiplier;
        }

        Animator fxAnim = skillFx.GetComponent<Animator>();
        if (skill1Count < 3)
        {
            fxAnim.SetTrigger("Skill1");
            skill1Count++;
        }
        else
        {
            fxAnim.SetTrigger("Skill2");
            skill1Count = 0;
        }
    }
    public void EnableHitbox() => meleeHitbox.EnableHitBox();
    public void DisableHitbox() => meleeHitbox.DisableHitBox();
}