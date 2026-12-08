using UnityEngine;

public class Target : MonoBehaviour
{
    //just acts on doors for now, maybe abstract doors to be able to generalize targets
    public Door door;
    public Color target_hit_color = Color.green;
    private bool hit = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (!hit && collision.gameObject.CompareTag("Projectile"))
        {
            hit = true;
            door.Open();
            GetComponent<MeshRenderer>().material.color = target_hit_color;
        }
    }
}
