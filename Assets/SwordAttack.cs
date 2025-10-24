using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    public Collider2D swordCollider;
    public float damage = 3;
    Vector2 rightAttackOffset;

    private void Start() {
        rightAttackOffset = transform.position;
    }

    void Update() {
        // ตรวจจับการคลิกเมาส์ซ้าย
        if (Input.GetMouseButtonDown(0)) // 0 คือคลิกซ้าย
        {
            AttackRight(); // หรือ AttackLeft() หากต้องการโจมตีทางซ้าย
        }
        else if (Input.GetMouseButtonUp(0))
        {
            StopAttack(); // หยุดการโจมตีเมื่อปล่อยคลิกเมาส์
        }
    }

    public void AttackRight() {
        swordCollider.enabled = true; // เปิดใช้งาน Collider
        transform.localPosition = rightAttackOffset;
    }

    public void AttackLeft() {
        swordCollider.enabled = true; // เปิดใช้งาน Collider
        transform.localPosition = new Vector3(rightAttackOffset.x * -1, rightAttackOffset.y);
    }

    public void StopAttack() {
        swordCollider.enabled = false; // ปิดการใช้งาน Collider เมื่อหยุดการโจมตี
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "Enemy") {
            // ทำการโจมตีศัตรู
            Enemy enemy = other.GetComponent<Enemy>();

            if (enemy != null) {
                enemy.Health -= damage;
            }
        }
    }
}
