using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseInputs : MonoBehaviour
{
    public GameObject SlingshotPelletPrefab;
    public float z_distance = 1f;
    public float min_sling_force = 10f;
    public float max_sling_force = 30f;
    public float max_charge_time = 1.5f;
    public bool has_slingshot = false;

    public RatController rat;

    public GameObject MarkerPrefab;
    public LayerMask HitClickMask;
    public LayerMask BlockClickMask;

    private GameObject CurrentMarker;
    private float charge_start_time = 0f;

    public TMP_Text dialogue_box;
    public float talk_distance = 2f;
    public string[] rat_voicelines = { };
    public void OnFire(InputValue value)
    {
        float charge_total_time;
        float sling_force_percentage;
        float sling_force;

        Vector2 mouse_screen_pos;
        Vector3 mouse_world_pos;
        GameObject new_pellet;
        if (!has_slingshot)
        {
            return;
        }
        if (value.isPressed)
        {
            charge_start_time = Time.time;
        }
        else
        {
            charge_total_time = Time.time - charge_start_time;
            charge_start_time = 0f;
            sling_force_percentage = Mathf.Clamp01(charge_total_time / max_charge_time);
            sling_force = (max_sling_force - min_sling_force) * sling_force_percentage + min_sling_force;
            mouse_screen_pos = Mouse.current.position.ReadValue();
            mouse_world_pos = Camera.main.ScreenToWorldPoint(new Vector3(mouse_screen_pos.x, mouse_screen_pos.y, z_distance));
            new_pellet = Instantiate(SlingshotPelletPrefab, mouse_world_pos, Quaternion.identity);
            new_pellet.GetComponent<Rigidbody>().AddForce(Camera.main.transform.forward * sling_force, ForceMode.Impulse);
            Destroy(new_pellet, 4.20f);
        }
    }

    public void OnMark(InputValue value)
    {
        Vector2 mouse_screen_pos;
        Vector3 mouse_world_pos;
        Ray ray;
        RaycastHit hit;

        if (value.isPressed)
        {
            mouse_screen_pos = Mouse.current.position.ReadValue();
            ray = Camera.main.ScreenPointToRay(new Vector3(mouse_screen_pos.x, mouse_screen_pos.y, 0));
            if (Physics.Raycast(ray, out hit, 100f, HitClickMask | BlockClickMask, QueryTriggerInteraction.Ignore))
            {
                if (((1 << hit.collider.gameObject.layer) & BlockClickMask) != 0)
                {
                    return;
                }
                mouse_world_pos = hit.point;
                if (CurrentMarker != null)
                {
                    Destroy(CurrentMarker);
                }
                CurrentMarker = Instantiate(MarkerPrefab, mouse_world_pos, Quaternion.identity);
                rat.RatGoTo(mouse_world_pos);
            }
        }
    }

    public void OnWhistle(InputValue value)
    {
        if (value.isPressed)
        {
            rat.Whistle();
            if (CurrentMarker != null)
            {
                Destroy(CurrentMarker);
            }
        }
    }

    public void OnInteract(InputValue value)
    {
        if (value.isPressed && Vector3.Distance(transform.position,rat.transform.position) < talk_distance)
        {
            if (rat_voicelines.Length <= 0)
            {
                Debug.Log("Error here, no voicelines for rat");
                return;
            }
            dialogue_box.text = rat_voicelines[Random.Range(0, rat_voicelines.Length)];
            CancelInvoke(nameof(ClearDialogueBox));
            Invoke(nameof(ClearDialogueBox), 3f);
        }
    }

    public void ClearDialogueBox()
    {
        dialogue_box.text = "";
    }
}
