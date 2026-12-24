using UnityEngine;

public class SlingshotPelletPickup : MonoBehaviour
{
    public int pickup_ammo_increase = 5;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Pet"))
        {
            GameSystem.game_system.ChangeAmmoCount(pickup_ammo_increase);
            GameSystem.game_system.PlayPickup();
            Destroy(gameObject);
        }
    }
}
