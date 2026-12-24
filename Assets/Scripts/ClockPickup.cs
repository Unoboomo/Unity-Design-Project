using UnityEngine;

public class ClockPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Pet"))
        {
            GameSystem.game_system.AddTime(10.0f);
            GameSystem.game_system.PlayPickup();
            Destroy(gameObject);
        }
    }
}
