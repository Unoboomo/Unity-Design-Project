using UnityEngine;

public class LookRotation : MonoBehaviour
{
    public GameObject player;
    private Rigidbody playerRB;
    private Vector3 initialTransform;
    private Quaternion lastRotation;

    void Start()
    {
        //get and store the rigedbody component attatched to the player
        playerRB = player.GetComponent<Rigidbody>();
        initialTransform = transform.position;
    }
    void LateUpdate()
    {

        Vector3 move_velocity = new Vector3(playerRB.linearVelocity.x, 0f, playerRB.linearVelocity.z);
        if (move_velocity.magnitude > 0.3f)
        {
            transform.rotation = Quaternion.LookRotation(move_velocity.normalized, Vector3.up);
            lastRotation = transform.rotation;
        }
        else
        {
            transform.rotation = lastRotation;
        }
            
        
    }
}
