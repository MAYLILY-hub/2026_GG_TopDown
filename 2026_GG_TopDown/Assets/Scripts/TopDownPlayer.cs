using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownPlayer : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float frameTime = 0.15f;
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
    public DialogueBox dialogueBox;

    [Header("Ranged Attack (Magic)")]
    public GameObject magicPrefab;
    public Transform firePoint;        // 비워두면 플레이어 위치에서 발사
    public float fireCooldown = 0.25f;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;
    private float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        if (moveInput != Vector2.zero) { facingDir = moveInput; }
    }

    // Player Input 기본값에서 SpaceBar 입력 시 호출됨
    void OnJump(InputValue value)
    {
        if (!value.isPressed) return;
        if (dialogueBox != null && dialogueBox.isOpen) return;
        if (Time.time < nextFireTime) return;
        if (magicPrefab == null) return;

        nextFireTime = Time.time + fireCooldown;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject magicObj = Instantiate(magicPrefab, spawnPos, Quaternion.identity);

        MagicProjectile projectile = magicObj.GetComponent<MagicProjectile>();
        if (projectile != null)
        {
            projectile.SetDirection(facingDir);
        }
    }

    void Update()
    {
        if (dialogueBox.isOpen) { moveInput = Vector2.zero; }
        rb.linearVelocity = moveInput * moveSpeed;
        if (facingDir.y > 0) { currentSprites = upSprites; }
        else if (facingDir.y < 0) { currentSprites = downSprites; }
        else if (facingDir.x < 0) { currentSprites = leftSprites; }
        else { currentSprites = rightSprites; }
        if (moveInput != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;
            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex += 1;
                if (frameIndex >= currentSprites.Length) { frameIndex = 0; }
            }
        }
        else { frameIndex = 0; }
        sr.sprite = currentSprites[frameIndex];
    }
}