using UnityEngine;

public class Door : MonoBehaviour
{
    public Vector3 door_open_direction;
    public float door_open_speed;

    private Vector3 door_open_position;
    private Vector3 door_closed_position;
    private bool door_is_open =false;
    void Start()
    {
        door_closed_position = transform.position;
        door_open_direction = new Vector3(System.Math.Sign(door_open_direction.x), System.Math.Sign(door_open_direction.y), System.Math.Sign(door_open_direction.z));
        door_open_position = door_closed_position + Vector3.Scale(door_open_direction, transform.localScale);
    }

    void Update()
    {
        Vector3 move_target;
        if(door_is_open)
        {
            move_target = door_open_position;
        }
        else
        {
            move_target = door_closed_position;
        }
        if (!Vector3.Equals(move_target,transform.position))
        {
            transform.position = Vector3.MoveTowards(transform.position, move_target, door_open_speed * Time.deltaTime);
        }
    }

    public void Open()
    {
        door_is_open = true;
    }

    public void Close()
    {
        door_is_open = false;
    }
}
