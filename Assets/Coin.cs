using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue; // กำหนดค่าของคอยน์ เช่น 1, 2, หรือ 3

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.CollectCoins(coinValue); // เพิ่มคอยน์ให้ Player
                Destroy(gameObject); // ทำลายคอยน์เมื่อเก็บแล้ว
            }
        }
    }
}
