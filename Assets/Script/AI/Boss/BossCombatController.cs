using System.Collections;
using UnityEngine;

public class BossCombatController : MonoBehaviour
{
    public BossModelController model;
    public Transform player;
    public Collider2D bossCollider;   // gán collider của boss
    public Collider2D playerCollider; // gán collider của player

    public float attackCooldown = 2f;
    public float attackRange = 1f;

    [Header("Damage")]
    [SerializeField] private int meleeDamage = 50;
    [SerializeField] private float hitDelay = 0.4f; // lúc vũ khí chạm trong animation
    [SerializeField] private GameObject skillPrefab;
    [SerializeField] private float skillDamageMultiplier = 2f;

    private float lastAttack = -999f;
    private bool isPhase2 = false;
    private AbstractEnemy enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<AbstractEnemy>();
    }

    public void EnterPhase2()
    {
        isPhase2 = true;
        StopAllCoroutines();
        lastAttack = Time.time; // chờ animation xuất hiện xong rồi mới đánh
    }

    public void Attack()
    {
        if (Time.time < lastAttack + attackCooldown) return;

        if (IsPlayerInRange())
        {
            lastAttack = Time.time;

            // Phase 1 chém bằng "Attack2", phase 2 chém bằng "Attack"
            model.Animator.SetTrigger(isPhase2 ? "Attack" : "Attack2");
            StartCoroutine(HitAfterDelay());
        }
        else if (isPhase2)
        {
            lastAttack = Time.time;

            model.Animator.SetTrigger("Attack2");
            PlaySkill();
        }
    }

    // Người chơi lùi ra kịp trước khi vũ khí chạm thì né được
    private IEnumerator HitAfterDelay()
    {
        yield return new WaitForSeconds(hitDelay);

        if (enemy.GetHealthSystem().IsDead() || !IsPlayerInRange()) yield break;

        Bandit target = player.GetComponent<Bandit>();
        if (target != null && !target.isDead)
            target.Damage(meleeDamage);
    }

    private bool IsPlayerInRange()
    {
        // Tính khoảng cách chính xác dựa trên center của collider
        return Vector2.Distance(
            bossCollider.bounds.center,
            playerCollider.bounds.center
        ) < attackRange;
    }

    public void PlaySkill()
    {
        if (skillPrefab == null) return;

        Vector3 pos = player.position + new Vector3(0, 0.45f, 0);
        GameObject skillFx = Instantiate(skillPrefab, pos, Quaternion.identity);

        SkillEffect effect = skillFx.GetComponent<SkillEffect>();
        effect.target = player;
        effect.damageMultiplier = skillDamageMultiplier;

        skillFx.GetComponent<Animator>().SetTrigger("Skill2");
    }
}
