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
        source = GetComponent<AudioSource>();
        SetCountText();
        SetHealthText();
        if(gameover==false)
        {
            Time.timeScale = 1f;
        }
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            RB.linearVelocity = transform.forward * front_speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S))
        {
            RB.linearVelocity = -transform.forward * back_speed * Time.deltaTime;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Player_Health<=0 || win == true)
        {
            if(gameover==false)
            {
                gameover = true;
                GameOver();
            }
        }
        if (Input.GetKeyDown(KeyCode.W))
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
        if (Input.GetKey(KeyCode.A))
        {
            playerTransform.Rotate(0, -beside_speed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            playerTransform.Rotate(0, beside_speed * Time.deltaTime, 0);
        }
        if (walking == true)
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
            front_speed = previous_speed;
        }
        if(equipGun == true)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GameObject b = Instantiate(bullets, firePoint.position, firePoint.rotation);
                Bullet bulletScript = b.GetComponent<Bullet>();
                bulletScript.SetPlayer(this);
                Rigidbody rb_b = b.GetComponent<Rigidbody>();
                rb_b.AddForce(firePoint.forward * 1000f);
            }
        }
        if(Enemy_Killed!=0 || Collection_PickUp!=0) //detect if player get any points then open the door to next level
        {
            if (Door != null)
            {
                source.PlayOneShot(DoorSound, 1.0f);
                Destroy(Door);
            }
        }
    }

    public void SetCountText()
    {
        countText.text = "Enemy: " + Enemy_Killed.ToString() + "\nCollection: " + Collection_PickUp.ToString();
    }

    public void SetHealthText()
    {
        HealthText.text = "Health: " + Player_Health.ToString();
    }

    void GameOver()
    {
        source.PlayOneShot(GameOverSound, 1.0f);
        GameOverScript.Setup(Enemy_Killed, Collection_PickUp, win);
    }
}
