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
        if (other.gameObject.CompareTag("Enemy"))
        {
            other.gameObject.SetActive(false);
            playerMovement.Enemy_Killed++;
            playerMovement.SetCountText();
        }
        Destroy(gameObject);
    }
}
