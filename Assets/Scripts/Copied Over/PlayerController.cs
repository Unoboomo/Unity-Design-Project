using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // The rigedbody of the player
    private Rigidbody playerRigedBody;

    //stores the x and y movement values
    private float movementX;
    private float movementY;
    private bool jumping;
    private bool dashing;
    private bool hasKey = false;
    //the speed at which the player moves
    public float speed = 0.0f;

    public float jump_speed;
    public float dash_speed;
    public GameObject winTextObject;
    public int player_lives;
    private Vector3 respawn_point;
    public TextMeshProUGUI lifeText;
    public AudioSource pickupSound;
    private QuestGiver questGiver;
    public GameObject interactPrompt;
    //Start is called before the first frame, and never again
    void Start()
    {
        //get and store the rigedbody component attatched to the player
        playerRigedBody = GetComponent<Rigidbody>();
        respawn_point = transform.position;
        SetLifeText();
    }

    //This function is called when a move input is detected
    void OnMove(InputValue movementValue)
    {
        //convert the input into a 2d vector
        Vector2 movementVector = movementValue.Get<Vector2>();

        //store the x and y components of the movement
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed && Mathf.Abs(playerRigedBody.linearVelocity.y) < 0.07f)
        {
            jumping = true;
        }
    }

    void OnSprint(InputValue value)
    {
        if (value.isPressed)
        {
            dashing = true;
        }
    }
    void OnInteract(InputValue value)
    {
        if (value.isPressed && questGiver != null)
        {
            questGiver.Talk(hasKey);
        }
    }
    //Fixed Update is called once per fixed frame-rate frame
    void FixedUpdate()
    {
        //creates a 3d movement vector using the x and y input components
        Vector3 movementVector = new Vector3 (movementX, 0.0f, movementY);

        playerRigedBody.AddForce(movementVector * speed);
        if (jumping)
        {
            playerRigedBody.AddForce(new Vector3(0, jump_speed, 0), ForceMode.Impulse);
            jumping = false;
        }
        if (dashing)
        {
            Vector3 move_dir = Vector3.Normalize(new Vector3(playerRigedBody.linearVelocity.x,0, playerRigedBody.linearVelocity.z));
            playerRigedBody.AddForce(move_dir * dash_speed, ForceMode.Impulse);
            dashing = false;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            PlayerDeath();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp")) 
        {
            other.gameObject.SetActive(false);
            PickupParentSystem.count++;
            PickupParentSystem.check_count = true;
            if (pickupSound)
            {
                pickupSound.Play();
            }
        }
        if (other.gameObject.CompareTag("KillFloor"))
        {
            PlayerDeath();
        }
        if (other.gameObject.CompareTag("Teleporter"))
        {
            SceneManager.LoadScene(1);
        }
        if (other.gameObject.CompareTag("Win"))
        {
            if (winTextObject)
            {
                winTextObject.SetActive(true);
            }
        }
        if (other.gameObject.CompareTag("QuestGiver"))
        {
            questGiver = other.GetComponent<QuestGiver>();
            if (interactPrompt)
            {
                interactPrompt.SetActive(true);
            }
            //show "press e to talk"
        }
        if (other.gameObject.CompareTag("Key"))
        {
            other.gameObject.SetActive(false);
            hasKey = true;
            if (pickupSound)
            {
                pickupSound.Play();
            }
        }
        if (other.gameObject.CompareTag("LifeUp"))
        {
            other.gameObject.SetActive(false);
            player_lives++;
            SetLifeText();
            if (pickupSound)
            {
                pickupSound.Play();
            }
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("QuestGiver"))
        {
            if (questGiver != null) {
                questGiver.CloseDialogue();
                questGiver=null;
            }
            if (interactPrompt)
            {
                interactPrompt.SetActive(false);
            }
        }
    }
    void PlayerDeath()
    {
        if (player_lives > 1)
        {
            player_lives--;
            SetLifeText();
            PlayerRespawn();
        }
        else
        {
            Destroy(gameObject);
            if (winTextObject)
            {
                winTextObject.gameObject.SetActive(true);
                winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            player_lives = 3;
        }
    }

    void PlayerRespawn()
    {
        transform.position = respawn_point;
        transform.rotation = Quaternion.Euler(new Vector3(0,0,0));
        playerRigedBody.linearVelocity = Vector3.zero;
        playerRigedBody.angularVelocity = Vector3.zero;

    }
    void SetLifeText()
    {
        if (lifeText)
        {
            lifeText.text = "Lives: " + player_lives.ToString();
        }
    }
}
