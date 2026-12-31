using CodeMonkey.HealthSystemCM;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAi : MonoBehaviour
{
    [SerializeField] private bool isMage = false;

    // Thiet lap State Machine
    private enum State
    {
        Roaming,
        Chasing,
        Attack,
        Dead

    }
    private State state;
    private AbstractEnemy motor;

    // Khai bao vi tri
    private Vector2 startPos;
    private Vector2 roamPos;

    // Tam trang thai
    [Header("State Machine Property")]
    public Transform player;
    public float detectRange = 5f;
    public float loseRange = 8f;
    public float attackRange = 3f;

    // Chi boss dung phan nay, quai thuong giu nguyen cach danh cu
    [Header("Boss")]
    [SerializeField] private bool isBoss = false;
    [SerializeField] private float bossAttackStart = 1f; // Lai gan hon muc nay thi danh
    [SerializeField] private float bossAttackStop = 1.4f; // Ra xa hon muc nay thi duoi tiep
    private Bandit playerBandit;
    private void Awake()
    {
        motor = GetComponent<AbstractEnemy>();
        state = State.Roaming;
    }
    private void Start()
    {
        // Vi tri bat dau di chuyen quanh do
        startPos = transform.position;
        roamPos = GetRoamPosition();
        playerBandit = player.GetComponent<Bandit>();
    }
    private void Update()
    {
        if (isBoss)
            CheckBossState();

        switch (state)
        {
            case State.Roaming:
                motor.MoveTo(roamPos);

                if (Vector2.Distance(transform.position, roamPos) < 0.5f)
                    roamPos = GetRoamPosition();
                
                if (Vector2.Distance(transform.position, player.position) < detectRange && !BossShouldIgnorePlayer())
                    state = State.Chasing;

                break;

            case State.Chasing:
                motor.MoveTo(new Vector2(player.position.x + 0.5f, player.position.y + 0.45f));

                if (Vector2.Distance(transform.position, player.position) > loseRange)
                {
                    state = State.Roaming;
                    roamPos = GetRoamPosition();
                }

                if (isBoss)
                {
                    if (Vector2.Distance(transform.position, player.position) < bossAttackStart)
                        state = State.Attack;
                }
                else if (isMage && Vector2.Distance(transform.position, player.position) < attackRange)
                {
                        state = State.Attack;
                }
                else if (Vector2.Distance(transform.position, player.position) < attackRange - 2f)
                {
                        state = State.Attack;
                }

                break;
            case State.Attack:
                if (isBoss)
                    motor.FaceTo(player.position);

                motor.Attack(transform.position, attackRange);

                if (Vector2.Distance(transform.position, player.position) > (isBoss ? bossAttackStop : attackRange))
                    state = State.Chasing;
                break;
            case State.Dead:

                break;
        }
    }
    // Boss chet thi dung han, nguoi choi guc thi boss thoi danh
    private void CheckBossState()
    {
        if (motor.GetHealthSystem().IsDead())
        {
            state = State.Dead;
        }
        else if (BossShouldIgnorePlayer() && state != State.Roaming)
        {
            state = State.Roaming;
            roamPos = GetRoamPosition();
        }
    }
    private bool BossShouldIgnorePlayer()
    {
        return isBoss && playerBandit != null && playerBandit.isDead;
    }
    public void SetBossAttackRange(float start, float stop)
    {
        bossAttackStart = start;
        bossAttackStop = stop;
    }
    private Vector2 GetRoamPosition()
    {
        return startPos + Random.insideUnitCircle * 3f;
    }
}
