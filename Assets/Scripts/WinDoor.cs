using UnityEngine;

public class WinDoor : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>(); //declare the playerMovement script and change the state of bool win
            playerMovement.win = true;
        }
    }
}
