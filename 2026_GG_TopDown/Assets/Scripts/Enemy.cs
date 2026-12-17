using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("이동 및 추적 설정")]
    public float moveSpeed = 2f;
    public float chaseSpeed = 3f;        // 플레이어 추적 속도 (원하면 moveSpeed와 같게 설정)
    public float chaseRange = 5f;        // 플레이어 감지 범위
    public Transform player;

    [Header("순찰(Collider2D) 설정")]
    public Collider2D[] waypoints;        // 순찰할 목표 Collider2D 목록
    public float arriveThreshold = 0.1f; // 콜라이더 도착 판정 여유 거리
    public float waitTime = 0.5f;        // 도착 후 대기 시간
    public bool loop = true;             // 마지막 콜라이더 후 처음부터 반복 여부

    [Header("방향별 스프라이트 설정")]
    public float frameTime = 0.15f;
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    [Header("체력 설정")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("사망 시 나타날 오브젝트")]
    public GameObject sceneMoveObject;   // SceneMove 스크립트가 붙은 오브젝트 연결

    [Header("기존 연동 요소")]
    public DialogueBox dialogueBox;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int currentIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;

    private Vector2 facingDir = Vector2.down;
    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        currentSprites = downSprites;
    }

    void Update()
    {
        // 대화창이 열려 있으면 즉시 정지
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            rb.linearVelocity = Vector2.zero;
            UpdateVisuals(Vector2.zero);
            return;
        }

        // 플레이어가 추적 범위 안에 있으면 추적 우선
        if (player != null)
        {
            Vector2 toPlayer = player.position - transform.position;
            if (toPlayer.magnitude <= chaseRange)
            {
                isWaiting = false;
                waitTimer = 0f;
                Vector2 chaseDir = toPlayer.normalized;
                rb.linearVelocity = chaseDir * chaseSpeed;
                UpdateVisuals(rb.linearVelocity);
                return;
            }
        }

        // 범위 밖일 때는 지정된 Collider2D 경로로 순찰
        PatrolWaypoints();
        UpdateVisuals(rb.linearVelocity);
    }

    private void UpdateVisuals(Vector2 velocity)
    {
        if (sr == null) return;

        bool isMoving = velocity.sqrMagnitude > 0.001f;

        if (isMoving)
        {
            facingDir = velocity.normalized;

            // 플레이어 스크립트와 동일한 우선순위로 방향 스프라이트 선택
            if (facingDir.y > 0.5f && upSprites != null && upSprites.Length > 0)
            {
                currentSprites = upSprites;
            }
            else if (facingDir.y < -0.5f && downSprites != null && downSprites.Length > 0)
            {
                currentSprites = downSprites;
            }
            else if (facingDir.x < 0f && leftSprites != null && leftSprites.Length > 0)
            {
                currentSprites = leftSprites;
            }
            else if (rightSprites != null && rightSprites.Length > 0)
            {
                currentSprites = rightSprites;
            }

            if (currentSprites != null && currentSprites.Length > 0)
            {
                frameTimer -= Time.deltaTime;
                if (frameTimer <= 0f)
                {
                    frameTimer = frameTime;
                    frameIndex = (frameIndex + 1) % currentSprites.Length;
                }
            }
        }
        else
        {
            frameIndex = 0;
            frameTimer = 0f;
        }

        if (currentSprites != null && currentSprites.Length > 0)
        {
            int safeIndex = Mathf.Clamp(frameIndex, 0, currentSprites.Length - 1);
            if (currentSprites[safeIndex] != null)
            {
                sr.sprite = currentSprites[safeIndex];
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (damageAmount <= 0 || currentHealth <= 0) return;

        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        if (sceneMoveObject != null)
        {
            sceneMoveObject.SetActive(true);
        }
        Destroy(gameObject);
    }

    private void PatrolWaypoints()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Collider2D targetCollider = waypoints[currentIndex];
        if (targetCollider == null)
        {
            AdvanceWaypoint();
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isWaiting)
        {
            rb.linearVelocity = Vector2.zero;
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                AdvanceWaypoint();
            }
            return;
        }

        Vector2 targetPoint = targetCollider.ClosestPoint(rb.position);
        Vector2 toTarget = targetPoint - rb.position;

        if (targetCollider.OverlapPoint(rb.position) || toTarget.magnitude <= arriveThreshold)
        {
            rb.linearVelocity = Vector2.zero;

            if (waitTime > 0f)
            {
                isWaiting = true;
                waitTimer = waitTime;
            }
            else
            {
                AdvanceWaypoint();
            }
            return;
        }

        rb.linearVelocity = toTarget.normalized * moveSpeed;
    }

    private void AdvanceWaypoint()
    {
        if (currentIndex + 1 < waypoints.Length)
        {
            currentIndex++;
        }
        else if (loop)
        {
            currentIndex = 0;
        }
    }
}