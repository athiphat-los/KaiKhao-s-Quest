using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float collisionOffset = 0.05f;
    public ContactFilter2D movementFilter;
    public SwordAttack swordAttack;

    // Health-related variables
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false; // Track if the player is dead

    // HealthBar reference
    public HealthBar healthBar;

    // Coin-related variables
    private int coinType1Count = 0;
    private int coinType2Count = 0;
    private int coinType3Count = 0;
    private HUDManager hudManager;

    public int coinType1Goal = 40; // จำนวนคอยน์แบบที่ 1 ที่ต้องเก็บ
    public int coinType2Goal = 10; // จำนวนคอยน์แบบที่ 2 ที่ต้องเก็บ
    public int coinType3Goal = 3;  // จำนวนคอยน์แบบที่ 3 ที่ต้องเก็บ
    private AudioSource audioSource;
    public AudioClip CionSound;
    public AudioClip EnemySound;

    Vector2 movementInput;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;
    Animator animator;
    List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();

    bool canMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth; // Initialize health
        healthBar.SetMaxHealth((int)maxHealth); // Initialize health bar
        hudManager = FindObjectOfType<HUDManager>();
        audioSource = GetComponent<AudioSource>();
}
    


    private void FixedUpdate()
    {
        if (canMove && !isDead) // Prevent movement if dead
        {
            if (movementInput != Vector2.zero)
            {
                bool success = TryMove(movementInput);

                if (!success)
                {
                    success = TryMove(new Vector2(movementInput.x, 0));
                }

                if (!success)
                {
                    success = TryMove(new Vector2(0, movementInput.y));
                }
                
                animator.SetBool("isMoving", success);
            }
            else
            {
                animator.SetBool("isMoving", false);
            }

            if (movementInput.x < 0)
            {
                spriteRenderer.flipX = true;
            }
            else if (movementInput.x > 0)
            {
                spriteRenderer.flipX = false;
            }
        }
    }

    private bool TryMove(Vector2 direction) 
    {
        if (direction != Vector2.zero)
        {
            int count = rb.Cast(
                direction, 
                movementFilter, 
                castCollisions, 
                moveSpeed * Time.fixedDeltaTime + collisionOffset);

            if (count == 0)
            {
                rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    void OnMove(InputValue movementValue) 
    {
        movementInput = movementValue.Get<Vector2>();
    }

    void OnFire() 
    {
        animator.SetTrigger("swordAttack");
    }

    public void SwordAttack() 
    {
        LockMovement();

        if (spriteRenderer.flipX == true)
        {
            swordAttack.AttackLeft();
        }
        else
        {
            swordAttack.AttackRight();
        }
    }

    public void EndSwordAttack() 
    {
        UnlockMovement();
        swordAttack.StopAttack();
    }

    public void LockMovement() 
    {
        canMove = false;
    }

    public void UnlockMovement() 
    {
        canMove = true;
    }

    // Method to handle taking damage
    public void TakeDamage(float damage)
    {
        if (isDead) return; // Do nothing if already dead

        currentHealth -= damage;
        Debug.Log($"Player took {damage} damage. Current health: {currentHealth}");

        // Update health bar
        healthBar.SetHealth((int)currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Method to handle player death
    private void Die()
    {
        if (isDead) return;

        Debug.Log("Player has died!");
        isDead = true;
        animator.SetTrigger("Defeated");
        LockMovement();
        StartCoroutine(WaitForDeathAnimation());
    }

    private IEnumerator WaitForDeathAnimation()
    {
        yield return new WaitForSeconds(1.5f);
        gameObject.SetActive(false);
    }

    // Method to increase player health
    public void IncreaseHealth(float amount)
    {
        if (isDead) return; // Don't increase health if dead

        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        // Update health bar
        healthBar.SetHealth((int)currentHealth);
        Debug.Log($"Player's health increased by {amount}. Current health: {currentHealth}");
    }

    // Method to handle coin collection
    public void CollectCoin(int coinValue)
    {
        if (coinValue == 1) coinType1Count++;
        else if (coinValue == 2) coinType2Count++;
        else if (coinValue == 3) coinType3Count++;

        Debug.Log($"Collected coin of type {coinValue}. Counts: Type 1: {coinType1Count}, Type 2: {coinType2Count}, Type 3: {coinType3Count}");

        // Check if player has collected enough coins to win
        if (coinType1Count >= coinType1Goal && coinType2Count >= coinType2Goal && coinType3Count >= coinType3Goal)
        {
            WinGame();
        }
    }
    public void CollectCoins(int coinValue)
{
    if (coinValue == 1) 
    {
        coinType1Count++;
        hudManager.AddCoinType1(); // เพิ่มแต้มให้ HUD
        audioSource.PlayOneShot(CionSound);
    }
    else if (coinValue == 2) 
    {
        coinType2Count++;
        hudManager.AddCoinType2(); // เพิ่มแต้มให้ HUD
        audioSource.PlayOneShot(CionSound);
    }
    else if (coinValue == 3) 
    {
        coinType3Count++;
        hudManager.AddCoinType3(); // เพิ่มแต้มให้ HUD
        audioSource.PlayOneShot(CionSound);
    }

    Debug.Log($"Collected coin of type {coinValue}. Counts: Type 1: {coinType1Count}, Type 2: {coinType2Count}, Type 3: {coinType3Count}");

    // ตรวจสอบการชนะ
    if (coinType1Count >= coinType1Goal && coinType2Count >= coinType2Goal && coinType3Count >= coinType3Goal)
    {
        WinGame();
    }
}
public bool IsDead()
{
    return isDead;
}
    private void WinGame()
    {
        Debug.Log("You win the game!");
        // Implement further actions when winning the game, like displaying a message or stopping the game
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Enemy"))
    {
        TakeDamage(5f); // ลดพลัง 5 เมื่อชนกับศัตรูธรรมดา
        audioSource.PlayOneShot(EnemySound);
    }
    else if (collision.CompareTag("SuperEnemy"))
    {
        TakeDamage(50f); // ลดพลัง 50 เมื่อชนกับศัตรูประเภท SuperEnemy
        audioSource.PlayOneShot(EnemySound);
    }
}
    
}
