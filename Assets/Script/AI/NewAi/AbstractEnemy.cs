using CodeMonkey.HealthSystemCM;
using UnityEngine;

/// <summary>
/// Abstract base class for enemy AI in the game.
/// Handles movement, health, animation, and basic enemy behaviors.
/// Inherit from this class to implement specific enemy logic.
/// </summary>
public abstract class AbstractEnemy : MonoBehaviour, IGetHealthSystem
{
    /// <summary>
    /// Movement speed of the enemy.
    /// </summary>
    public float moveSpeed = 5f;

    /// <summary>
    /// Maximum health of the enemy.
    /// </summary>
    [SerializeField] protected int maxHealth = 100;

    /// <summary>
    /// Rigidbody2D component for physics-based movement.
    /// </summary>
    protected Rigidbody2D rb;

    /// <summary>
    /// Animator component for controlling animations.
    /// </summary>
    protected Animator anim;

    /// <summary>
    /// SpriteRenderer component for rendering the enemy sprite.
    /// </summary>
    protected SpriteRenderer sr;

    /// <summary>
    /// Stores the last position to determine movement.
    /// </summary>
    private Vector2 lastPosition;

    /// <summary>
    /// Health system for managing enemy health and death.
    /// </summary>
    protected HealthSystem healthSystem;

    /// <summary>
    /// True once death was handled, so hits on the body do not count as more kills.
    /// </summary>
    private bool deathHandled = false;

    /// <summary>
    /// Initializes components and health system.
    /// </summary>
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        lastPosition = rb.position;

        healthSystem = new HealthSystem(maxHealth);
        healthSystem.OnDead += HealthSystem_OnDead;
    }

    /// <summary>
    /// Called on start. Can be overridden by derived classes.
    /// </summary>
    protected virtual void Start()
    {

    }
    protected virtual Animator GetAnimator()
    {
        return anim;
    }

    /// <summary>
    /// Updates walking animation based on movement.
    /// </summary>
    protected virtual void FixedUpdate()
    {
        bool isWalking = Vector2.Distance(rb.position, lastPosition) > 0.001f;
        Animator a = GetAnimator();
        if (a != null)
            a.SetBool("isWalking", isWalking);
        else
            Debug.LogWarning($"{name}: Animator is NULL in FixedUpdate");

        lastPosition = rb.position;
    }

    /// <summary>
    /// Moves the enemy towards a target position.
    /// Flips sprite based on direction.
    /// </summary>
    /// <param name="targetPos">Target position to move towards.</param>
    public virtual void MoveTo(Vector2 targetPos)
    {
        Vector2 direction = (targetPos - rb.position).normalized;

        FaceTo(targetPos);

        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    /// <summary>
    /// Turns the enemy towards a position without moving it.
    /// </summary>
    public void FaceTo(Vector2 targetPos)
    {
        float directionX = targetPos.x - rb.position.x;

        if (directionX > 0)
        {
            transform.localScale = new Vector3(2.07f, 2.07f, 2.07f);
        }
        else if (directionX < 0)
        {
            transform.localScale = new Vector3(-2.07f, 2.07f, 2.07f);
        }
    }

    /// <summary>
    /// Stops the enemy's movement.
    /// </summary>
    public virtual void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    /// <summary>
    /// Applies damage to the enemy.
    /// </summary>
    /// <param name="damage">Amount of damage to apply.</param>
    public void Damage(int damage)
    {
        healthSystem.Damage(damage);
    }

    /// <summary>
    /// Handles enemy death: plays animation, stops movement, destroys object.
    /// </summary>
    public virtual void HealthSystem_OnDead(object sender, System.EventArgs e)
    {
        if (deathHandled) return;
        deathHandled = true;

        Animator a = GetAnimator();
        if (a != null)
            a.SetBool("Dead", true);
        else
            Debug.LogWarning($"{name}: Animator is NULL in FixedUpdate");
        // anim.SetBool("Dead", true);
        Stop();

        // Call game manager to increase kill count
        GameManager.instance.IncreaseKill();
        Destroy(gameObject, 1f);
    }

    /// <summary>
    /// Returns the health system instance.
    /// </summary>
    public HealthSystem GetHealthSystem() => healthSystem;

    /// <summary>
    /// Abstract method for enemy attack logic.
    /// </summary>
    /// <param name="pos">Target position.</param>
    /// <param name="attackRange">Attack range.</param>
    public abstract void Attack(Vector2 pos, float attackRange);

    /// <summary>
    /// Abstract method for playing skill effects.
    /// </summary>
    /// <param name="targetPos">Target position for skill effect.</param>
    public abstract void PlaySkillEffect(Vector2 targetPos);
    public virtual void SetAnimator(Animator a)
    {
        anim = a;
    }
    public virtual void SetSpriteRenderer(SpriteRenderer s)
    {
        sr = s;
    }
}