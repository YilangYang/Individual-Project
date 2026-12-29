using UnityEngine;

public class PickUp : MonoBehaviour
{
    public GameObject Gun; //connect to the Gun model in Player

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Gun.SetActive(true);
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>(); //declare the playerMovement script and change the bool inside
            playerMovement.equipGun = true;
            gameObject.SetActive(false); //hide current object
        }
    }
}
