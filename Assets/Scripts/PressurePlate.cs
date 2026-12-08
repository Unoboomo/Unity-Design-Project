using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    //just acts on doors for now, maybe abstract doors to be able to generalize targets
    public Door door;
    public int required_weight = 1;
    private int count = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (TriggersPressurePlate(other))
        {
            count++;
        }
        if (count >= required_weight)
        {
            door.Open();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (TriggersPressurePlate(other))
        {
            count--;
        }
        if (count < required_weight)
        {
            door.Close();
        }
    }

    private bool TriggersPressurePlate(Collider other)
    {
        if (other.CompareTag("Pet") || other.CompareTag("Player") || other.CompareTag("Crate"))
        {
            return true;
        }
        return false;
    }
}
