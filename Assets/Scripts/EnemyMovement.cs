using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;
    private float distanceRemain;
    public Animator animator;
    public float attackRate = 1f;
    private float nextAttackTime = 0f;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        distanceRemain = Vector3.Distance(transform.position, player.position); //distanceRemain is used to store the distance between enemy and player

        if (distanceRemain<10f)
        {
            if(distanceRemain<2f && Time.time >= nextAttackTime) //set the attack distance and the attack rate of Enemy
            {
                PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
                playerMovement.Player_Health--;
                playerMovement.SetHealthText();
                nextAttackTime = Time.time + attackRate; //refresh the attack time
            }
            navMeshAgent.isStopped = false;
            navMeshAgent.SetDestination(player.position); //let Enemy walk to the Player under NavMesh Surface
            animator.SetTrigger("Walk");
            animator.ResetTrigger("idle");
        }
        else
        {
            navMeshAgent.isStopped=true;
            navMeshAgent.ResetPath();
            animator.ResetTrigger("Walk");
            animator.SetTrigger("idle");
        }
    }
}
