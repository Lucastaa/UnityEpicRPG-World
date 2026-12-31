using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using CodeMonkey.HealthSystemCM;

public class Bandit : MonoBehaviour, IGetHealthSystem
{
    public Vector2 inputVec;

    public Animator             m_animator;
    private Rigidbody2D         m_body2d;
    public bool isDead;

    private PlayerModel model;

    [SerializeField] float      m_speed = 4.0f;
    public bool                 m_combatIdle = false;

    [Header("Luot (Shift trai)")]
    [SerializeField] float      dashDistance = 3f;      // quang duong moi lan luot
    [SerializeField] float      dashDuration = 0.2f;    // thoi gian luot (giay)
    [SerializeField] float      dashCooldown = 0.8f;    // thoi gian cho giua hai lan luot (giay)
    [SerializeField] bool       dashNoDamage = true;    // khong mat mau trong luc luot
    [SerializeField] LayerMask  dashBlockLayers = 1 << 3; // trung layer nay (Enemy) thi dung luot
    [SerializeField] int        dashGhostCount = 5;     // so bong mo phia sau, 0 la tat
    [SerializeField] Color      dashGhostColor = new Color(0.6f, 0.85f, 1f, 0.5f);

    public bool IsDashing => dashStepsLeft > 0;

    private SpriteRenderer      m_sprite;
    private Collider2D          m_collider;
    private readonly RaycastHit2D[] dashHits = new RaycastHit2D[8];
    private Vector2             dashStep;
    private int                 dashStepsLeft;
    private int                 dashGhostInterval;
    private float               nextDashTime;

    private void Awake()
    {
        model = new PlayerModel(m_speed, 500);

        model.OnDeadEvent += OnPlayerDead;
        model.OnRespawnEvent += OnPlayerRespawn;
    }
    void Start () {
        m_animator = GetComponent<Animator>();
        m_body2d = GetComponent<Rigidbody2D>();
        m_sprite = GetComponent<SpriteRenderer>();
        m_collider = GetComponent<Collider2D>();
    }
	
    void OnMove(InputValue value)
    {
        inputVec = value.Get<Vector2>();
    }
    void OnInteract(InputValue value)
    {
        GameEventsManager.instance.inputEvents.SubmitPressed();
    }
    // Action "Sprint" co san trong InputSystem_Actions: Shift trai hoac nhan can trai tay cam
    void OnSprint(InputValue value)
    {
        if (value.isPressed)
            TryDash();
    }
    public bool TryDash()
    {
        if (isDead || IsDashing || Time.timeScale == 0f || Time.time < nextDashTime)
            return false;

        // Dung yen thi luot theo huong dang nhin (scale.x = -1 la nhin sang phai)
        Vector2 dir = inputVec != Vector2.zero
            ? inputVec.normalized
            : new Vector2(-Mathf.Sign(transform.localScale.x), 0f);

        if (dir.x != 0)
            transform.localScale = new Vector3(dir.x > 0 ? -1f : 1f, 1, 1);

        int steps = Mathf.Max(1, Mathf.RoundToInt(dashDuration / Time.fixedDeltaTime));
        dashStep = dir * dashDistance / steps;
        dashStepsLeft = steps;
        dashGhostInterval = dashGhostCount > 0 ? Mathf.Max(1, steps / dashGhostCount) : 0;
        nextDashTime = Time.time + dashDuration + dashCooldown;

        // Dang chem thi bo don chem de luot
        m_animator.ResetTrigger("Attack");
        m_animator.SetInteger("AnimState", 2);
        m_animator.Play("Run", 0, 0f);
        return true;
    }
    private void DashFixedUpdate()
    {
        if (dashGhostInterval > 0 && dashStepsLeft % dashGhostInterval == 0)
            DashGhost.Spawn(m_sprite, dashGhostColor);

        if (IsDashBlocked(out float freeDistance))
        {
            // Trung quai: chi di toi sat con quai roi ket thuc cu luot, het luon bat tu
            m_body2d.MovePosition(m_body2d.position + dashStep.normalized * freeDistance);
            dashStepsLeft = 0;
            return;
        }

        m_body2d.MovePosition(m_body2d.position + dashStep);
        dashStepsLeft--;
    }
    private bool IsDashBlocked(out float freeDistance)
    {
        const float Skin = 0.02f;      // khe ho nho de khong lun vao quai
        const float MinFacing = 0.3f;  // chi tinh quai o phia truoc, luot sat ben canh van duoc

        Vector2 dir = dashStep.normalized;
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(dashBlockLayers);

        int count = m_body2d.Cast(dir, filter, dashHits, dashStep.magnitude + Skin);
        freeDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = dashHits[i];

            // Dang dung sat quai thi normal khong tin duoc, xet theo vi tri cua no
            Vector2 toEnemy = hit.distance > Skin
                ? -hit.normal
                : (Vector2)(hit.collider.bounds.center - m_collider.bounds.center).normalized;

            if (Vector2.Dot(toEnemy, dir) > MinFacing)
                freeDistance = Mathf.Min(freeDistance, Mathf.Max(0f, hit.distance - Skin));
        }
        return freeDistance < float.MaxValue;
    }
    void FixedUpdate()
    {
        if (IsDashing)
        {
            DashFixedUpdate();
            return;
        }

        if (m_animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            return;

        Vector2 nextVec = inputVec * model.Speed * Time.fixedDeltaTime;
        m_body2d.MovePosition(m_body2d.position + nextVec);

        UpdateAnimationState();
    }
    private void UpdateAnimationState()
    {
        if (Mathf.Abs(inputVec.x) > Mathf.Epsilon || Mathf.Abs(inputVec.y) > Mathf.Epsilon)
        {
            m_animator.SetInteger("AnimState", 2);
            return;
        }

        if (m_combatIdle)
        {
            m_animator.SetInteger("AnimState", 1);
            return;
        }

        m_animator.SetInteger("AnimState", 0);
    }
    void LateUpdate()
    {
        if (inputVec.x != 0 && !IsDashing)
        {
            float flipX = inputVec.x > 0 ? -1f : 1f;
            transform.localScale = new Vector3(flipX, 1, 1);
        }
    }
    public void Damage(int dmg)
    {
        if (dashNoDamage && IsDashing)
            return;

        model.TakeDamage(dmg);
    }
    public HealthSystem GetHealthSystem()
    {
        return model.Health;
    }
    private void OnPlayerDead()
    {
        inputVec = Vector2.zero;
        dashStepsLeft = 0;

        m_body2d.linearVelocity = Vector2.zero;
        m_body2d.bodyType = RigidbodyType2D.Kinematic;

        StartCoroutine(RespawnRoutine());
    }
    IEnumerator RespawnRoutine()
    {
        isDead = true;
        m_animator.SetTrigger("Death");
        m_animator.SetBool("isDead", true);
        GetComponent<PlayerInput>().enabled = false;

        yield return new WaitForSeconds(5.5f);

        model.Respawn(500);
    }
    private void OnPlayerRespawn()
    {
        isDead = false;
        m_animator.SetTrigger("Recover");
        m_animator.SetBool("isDead", false);
        GetComponent<PlayerInput>().enabled = true;

        model.IsDead = false;   
        m_body2d.bodyType = RigidbodyType2D.Dynamic;
    }
}
