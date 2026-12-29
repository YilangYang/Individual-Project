using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public Animator animator;
    public Rigidbody RB;
    public Transform playerTransform;
    public float front_speed, back_speed, beside_speed, run_speed, previous_speed;
    public bool walking = false;
    public bool equipGun = false;
    public int Collection_PickUp = 0;
    public int Previous_Collection = 0;
    public int Enemy_Killed = 0;
    public int Previous_Enemy = 0;
    public GameObject bullets;
    public Transform firePoint;
    public int Player_Health = 5;
    public TextMeshProUGUI countText;
    public TextMeshProUGUI HealthText;
    public GameOver GameOverScript;
    public GameObject Door;
    public bool win=false;
    public bool gameover = false;
    private AudioSource source;
    public AudioClip DoorSound;
    public AudioClip GameOverSound;

    void Start()
    {
        source = GetComponent<AudioSource>(); //connect AudioSource component
        SetCountText(); //initialize the text of Count and Health
        SetHealthText();
        if(gameover==false) //when push the Restart button, the time freeze will cancel
        {
            Time.timeScale = 1f;
        }
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W)) //contorl the front and back movement of player
        {
            RB.linearVelocity = transform.forward * front_speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S))
        {
            RB.linearVelocity = -transform.forward * back_speed * Time.deltaTime;
        }
    }

    void Update()
    {
        if(Player_Health<=0 || win == true) //detect if reach the GameOver condition
        {
            if(gameover==false)
            {
                gameover = true; //avoid continue detecting when GameOver Screen has shown
                GameOver();
            }
        }
        if (Input.GetKeyDown(KeyCode.W)) //play each animation when player move
        {
            animator.SetTrigger("Walk");
            animator.ResetTrigger("idle");
            walking = true;
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            animator.ResetTrigger("Walk");
            animator.SetTrigger("idle");
            walking = false;
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            animator.SetTrigger("Walk");
            animator.ResetTrigger("idle");
        }
        if (Input.GetKeyUp(KeyCode.S))
        {
            animator.ResetTrigger("Walk");
            animator.SetTrigger("idle");
        }
        if (Input.GetKey(KeyCode.A)) //rotate the player and camera with A and D
        {
            playerTransform.Rotate(0, -beside_speed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            playerTransform.Rotate(0, beside_speed * Time.deltaTime, 0);
        }
        if (walking == true) //detcet if avaible to run
        {
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                front_speed = front_speed + run_speed;
            }
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                front_speed = previous_speed;
            }
        }
        else
        {
            front_speed = previous_speed; //avoid infinite addition of front_speed
        }
        if(equipGun == true)
        {
            if (Input.GetKeyDown(KeyCode.Space)) //shooting script
            {
                GameObject b = Instantiate(bullets, firePoint.position, firePoint.rotation);
                Bullet bulletScript = b.GetComponent<Bullet>();
                bulletScript.SetPlayer(this); //give a resouce to Bullet script that allow it to control the number(like Enemy_killed) in current script
                Rigidbody rb_b = b.GetComponent<Rigidbody>();
                rb_b.AddForce(firePoint.forward * 1000f); 
            }
        }
        if(Enemy_Killed!=0 || Collection_PickUp!=0) //detect if player get any points then open the door to next level
        {
            if (Door != null)
            {
                source.PlayOneShot(DoorSound, 1.0f); //play the sound for once
                Destroy(Door);
            }
        }
    }

    public void SetCountText() //set text function
    {
        countText.text = "Enemy: " + Enemy_Killed.ToString() + "\nCollection: " + Collection_PickUp.ToString();
    }

    public void SetHealthText()
    {
        HealthText.text = "Health: " + Player_Health.ToString();
    }

    void GameOver() //play the sound and run Setup function
    {
        source.PlayOneShot(GameOverSound, 1.0f);
        GameOverScript.Setup(Enemy_Killed, Collection_PickUp, win);
    }
}
