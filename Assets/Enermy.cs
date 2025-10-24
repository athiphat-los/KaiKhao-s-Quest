using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Animator animator;
    public Transform player;
    public float moveSpeed = 2f;

    public int maxHits = 3;
    private int currentHits = 0;

    public float Health {
        set {
            float previousHealth = health;
            health = value;

            if (health < previousHealth) {
                TakeDamage();
            }
        }
        get {
            return health;
        }
    }

    public float health = 3;

    private void Start() {
        animator = GetComponent<Animator>();
        if (player == null) {
            player = GameObject.FindWithTag("Player").transform;
        }
    }

    private void Update() {
        FollowPlayer();
    }

    public void FollowPlayer() {
        if(player != null) {
            Debug.Log("Following player...");
            float distance = Vector2.Distance(transform.position, player.position);

            if(distance > 0.1f) {
                transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
                animator.SetBool("isMoveing", true);
            } else {
                animator.SetBool("isMoveing", false);
            }
        } else {
            Debug.Log("Player not found");
        }
    }

    private void TakeDamage() {
        currentHits++;
        if (currentHits < maxHits) {
            hit();
        } else {
            Defeated();
        }
    }

    public void hit() {
        animator.SetBool("hit", true);
        Debug.Log($"Enemy hit! Hits taken: {currentHits}/{maxHits}");
        StartCoroutine(ResetHitParameter());
    }

    private IEnumerator ResetHitParameter() {
        yield return new WaitForSeconds(0.5f); // รอ 0.5 วินาที หรือตามที่คุณต้องการ
        animator.SetBool("hit", false);
    }

    public void Defeated() {
        animator.SetBool("Defeated", true);
        Debug.Log("Enemy defeated!");
        RemoveEnemy();
    }

    public void RemoveEnemy() {
        Destroy(gameObject);
    }
} 
