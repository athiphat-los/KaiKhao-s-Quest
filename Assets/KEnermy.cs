using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy4 : MonoBehaviour
{
    public float speed = 3f;  // ความเร็วในการเคลื่อนที่
    public float distance = 5f;  // ระยะทางที่ศัตรูจะเคลื่อนที่ไปมาระหว่างจุดสองจุด
    private bool movingRight = true;  // กำหนดให้เริ่มเคลื่อนที่ไปทางขวา

    private float leftBound;  // ขอบเขตซ้าย
    private float rightBound; // ขอบเขตขวา

    void Start()
    {
        // กำหนดขอบเขตซ้ายและขวาจากตำแหน่งปัจจุบัน
        leftBound = transform.position.x - distance;
        rightBound = transform.position.x + distance;
    }

    void Update()
    {
        if (movingRight)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);  // เคลื่อนที่ไปทางขวา

            if (transform.position.x >= rightBound)
            {
                movingRight = false;  // เปลี่ยนทิศทางเป็นซ้ายเมื่อถึงขอบขวา
            }
        }
        else
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);  // เคลื่อนที่ไปทางซ้าย

            if (transform.position.x <= leftBound)
            {
                movingRight = true;  // เปลี่ยนทิศทางเป็นขวาเมื่อถึงขอบซ้าย
            }
        }
    }
}
