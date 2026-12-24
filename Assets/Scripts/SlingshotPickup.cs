using UnityEngine;

public class SlingshotPickup : MonoBehaviour
{
    private void Start()
    {
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")||other.CompareTag("Pet"))
        {
            GameSystem.game_system.player_has_slingshot = true;
            GameSystem.game_system.PlayPickup();
            Destroy(gameObject);
        }
    }
}
