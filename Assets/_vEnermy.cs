using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KEnemy4 : MonoBehaviour
{
    public float speed = 3f;  // ความเร็วในการเคลื่อนที่
    public float distance = 5f;  // ระยะทางที่ศัตรูจะเคลื่อนที่ไปมาระหว่างจุดสองจุด

    private Vector2 startPosition;  // ตำแหน่งเริ่มต้นของศัตรู
    private Vector2 endPosition;    // ตำแหน่งปลายทางที่ศัตรูจะเคลื่อนไป

    void Start()
    {
        // กำหนดตำแหน่งเริ่มต้นและปลายทางจากตำแหน่งปัจจุบัน
        startPosition = new Vector2(transform.position.x - distance, transform.position.y);
        endPosition = new Vector2(transform.position.x + distance, transform.position.y);
    }

    void Update()
    {
        // ใช้ Mathf.PingPong เพื่อสลับตำแหน่งไปมาระหว่าง startPosition และ endPosition
        float time = Mathf.PingPong(Time.time * speed, 1);
        transform.position = Vector2.Lerp(startPosition, endPosition, time);  // เคลื่อนที่อย่างราบรื่นระหว่างสองจุด
    }
}