using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputs : MonoBehaviour
{
    public GameObject SlingshotPelletPrefab;
    public float z_distance = 1f;
    public float min_sling_force = 10f;
    public float max_sling_force = 30f;
    public float max_charge_time = 1.5f;
    
    public RatController rat;
    public TvController tv;

    public GameObject MarkerPrefab;
    public LayerMask HitClickMask;
    public LayerMask BlockClickMask;

    private GameObject CurrentMarker;
    private float charge_start_time = 0f;

    public float talk_distance = 2f;

    private void Start()
    {
    }
    public void OnFire(InputValue value)
    {
        float charge_total_time;
        float sling_force_percentage;
        float sling_force;

        Vector2 mouse_screen_pos;
        Vector3 mouse_world_pos;
        GameObject new_pellet;

        if (!GameSystem.game_system.player_has_slingshot)
        {
            return;
        }
        if (value.isPressed)
        {
            charge_start_time = Time.time;
        }
        else if (GameSystem.game_system.ammo_count > 0)
        {
            GameSystem.game_system.ChangeAmmoCount(-1);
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
        if (value.isPressed && Vector2.Distance(new Vector2(transform.position.x, transform.position.z), 
            new Vector2(tv.transform.position.x, tv.transform.position.z)) < talk_distance)
        {
            tv.TalkToTV();
        }
        else if (value.isPressed && Vector2.Distance(new Vector2(transform.position.x, transform.position.z),
            new Vector2(rat.transform.position.x, rat.transform.position.z)) < talk_distance)
        {
            rat.TalkToRat();
        }
    }

    public void OnRestart(InputValue value)
    {
        if (GameSystem.game_system.GameOver())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
