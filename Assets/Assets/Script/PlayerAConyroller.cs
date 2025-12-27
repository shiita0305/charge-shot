using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerAController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    public float firstDashForce = 400.0f;
    public float jumpForce = 600.0f;
    public float walkForce = 30.0f;
    public float maxWalkSpeed = 2.0f;
    public Sprite[] walkSprites;
    public Sprite jumpSprite;
    float time = 0;
    int idx = 0;
    SpriteRenderer spriteRenderer;
    public GameDirector gameDirector;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    private bool isGrounded;

    public GameObject bulletPrefab;
    public Transform firePoint; 
    public float fireRate = 0.5f; 
    private float fireTimer;

    // ---------- 追加部分 ----------
    public KeyCode chargeKey = KeyCode.A;
    public GameObject chargeBulletPrefab;

    private bool isCharging = false;
    private float chargeTimer = 0f;
    public float maxChargeTime = 2f;
   
    public float minChargeDamage = 10f;
    public float maxChargeDamage = 50f;

    public float minChargeSpeed = 10f;
    public float maxChargeSpeed = 25f;

    public float chargeMoveSlowMultiplier = 0.4f;  
    private float originalWalkForce;
    // --------------------------------

    void Start()
    {
        Application.targetFrameRate = 60;
        rigid2D = GetComponent<Rigidbody2D>(); 
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalWalkForce = walkForce;
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        fireTimer += Time.deltaTime;

        // ★通常弾発射★（チャージしていない時のみ）
        if (!isCharging && isGrounded && fireTimer >= fireRate)
        {
            FireBullet();
            fireTimer = 0f;
        }

        // ★チャージ開始★
        if (Input.GetKeyDown(chargeKey))
        {
            isCharging = true;
            chargeTimer = 0f;
            walkForce *= chargeMoveSlowMultiplier; // 移動を遅くする
        }

        // ★チャージ中★
        if (isCharging && Input.GetKey(chargeKey))
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Clamp(chargeTimer, 0, maxChargeTime);
        }

        // ★チャージ解放★
        if (isCharging && Input.GetKeyUp(chargeKey))
        {
            float percent = chargeTimer / maxChargeTime;

            float damage = Mathf.Lerp(minChargeDamage, maxChargeDamage, percent);
            float speed = Mathf.Lerp(minChargeSpeed, maxChargeSpeed, percent);

            FireChargeShot(damage, speed);

            walkForce = originalWalkForce;
            isCharging = false;
        }

        // ★移動処理★
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rigid2D.AddForce(transform.up * jumpForce);
        }

        if (rigid2D.linearVelocityX < maxWalkSpeed)
        {
            rigid2D.AddForce(transform.right * walkForce);
        }

        // ★アニメーション★
        if (rigid2D.linearVelocityY != 0)
        {
            spriteRenderer.sprite = jumpSprite;
        }
        else
        {
            time += Time.deltaTime;
            if (time > 0.1f)
            {
                time = 0;
                spriteRenderer.sprite = walkSprites[idx];
                idx = 1 - idx;
            }
        }

        // ★落下判定★
        if (transform.position.y < -50)
        {
            Destroy(gameObject);
            gameDirector.GameOver();
        }
    }

    void FireBullet()
    {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }

    void FireChargeShot(float damage, float speed)
    {
        GameObject obj = Instantiate(chargeBulletPrefab, firePoint.position, Quaternion.identity);

        var move = obj.GetComponent<BulletMove>();
        move.speed = speed;
        move.damage = damage;

        Debug.Log($"チャージショット発射 → Damage:{damage} Speed:{speed}");
    }
}
