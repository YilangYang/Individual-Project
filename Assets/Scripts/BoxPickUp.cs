using UnityEngine;

public class BoxPickUp : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>(); //declare the playerMovement script and change the number inside
            playerMovement.Collection_PickUp++;
            playerMovement.SetCountText(); //use the function of PlayerMovement script to fresh the text
            gameObject.SetActive(false); //hide current object
        }
    }
}
