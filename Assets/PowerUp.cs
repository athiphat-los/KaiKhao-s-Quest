using UnityEngine;

public class Powerup : MonoBehaviour
{
    public float healthIncrease = 15f; // The amount of health to increase

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();

            if (player != null)
            {
                player.IncreaseHealth(healthIncrease);
                Destroy(gameObject); // Remove the power-up after collection
            }
        }
    }
}
