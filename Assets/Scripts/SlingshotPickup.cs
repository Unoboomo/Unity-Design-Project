using UnityEngine;

public class SlingshotPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        MouseInputs inputs;
        if (other.CompareTag("Player"))
        {
            inputs = other.GetComponentInParent<MouseInputs>();
            if (inputs == null)
            {
                Debug.Log("Error here");
                return;
            }
            inputs.has_slingshot = true;
            Destroy(gameObject);
        }
    }
}
