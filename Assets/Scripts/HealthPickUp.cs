using UnityEngine;

public class HealthPickUp : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>(); //declare the playerMovement script and change the HP of player
            if(playerMovement.Player_Health<5) //only allow players to pick up Health if they are not full HP
            {
                playerMovement.Player_Health++;
                playerMovement.SetHealthText();//use the function of PlayerMovement script to fresh the text
                gameObject.SetActive(false); //hide the current object
            }
        }
    }
}
