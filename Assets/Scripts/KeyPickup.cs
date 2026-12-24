using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public Door door;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Pet"))
        {
            door.Open();
            GameSystem.game_system.PlayPickup();
            Destroy(gameObject);
        }
    }
}
