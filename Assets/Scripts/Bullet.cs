using UnityEngine;

public class Bullet : MonoBehaviour
{
    private PlayerMovement playerMovement;

    public void SetPlayer(PlayerMovement player)
    {
        playerMovement = player;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy")) //detect if the bullet touch the Enemy
        {
            other.gameObject.SetActive(false); //hide the Enemy that bullet touch
            playerMovement.Enemy_Killed++; //change the number of PlayerMovement script and fresh the text
            playerMovement.SetCountText();
        }
        Destroy(gameObject); //destroy the bullet when it touch a collider whatever it is Enemy
    }
}
