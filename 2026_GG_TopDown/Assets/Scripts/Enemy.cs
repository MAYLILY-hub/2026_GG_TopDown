using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 2f;
    public Collider2D[] waypoints;        // 이동할 목표 Collider2D 목록 (순서대로 이동)
    public float arriveThreshold = 0.1f; // 콜라이더 경계/중심 판정 여유 거리
    public float waitTime = 0.5f;        // 도착 후 다음 목표로 넘어가기 전 대기 시간
    public bool loop = true;             // 마지막 콜라이더 도착 후 처음으로 돌아갈지 여부

    [Header("기존 연동 요소")]
    public DialogueBox dialogueBox;

    private Rigidbody2D rb;
    private int currentIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 대화창이 열려 있거나 이동할 콜라이더가 없으면 정지
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 현재 목표 콜라이더가 비어있을 경우 다음으로 스킵
        Collider2D targetCollider = waypoints[currentIndex];
        if (targetCollider == null)
        {
            AdvanceWaypoint();
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 도착 후 대기 중일 때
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

        // 목표 콜라이더의 가장 가까운 지점(또는 중심) 계산
        Vector2 targetPoint = targetCollider.ClosestPoint(rb.position);
        Vector2 toTarget = targetPoint - rb.position;

        // 콜라이더 내부에 들어왔거나 지정된 거리 이내면 도착 처리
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

        // 목표 방향으로 이동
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
        // loop가 false이고 마지막 지점에 도달한 경우 currentIndex를 유지해 멈춤
    }
}