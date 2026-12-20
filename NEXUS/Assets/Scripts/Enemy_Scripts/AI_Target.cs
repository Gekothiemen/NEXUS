using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AI_Target : MonoBehaviour
{
    public float patrolRadius = 10f;
    public Transform playerPosition;
    public float attackDistance;
    private NavMeshAgent enemyAgent;
    private float playerDistance;
    public PlayerHealth playerhealth;
    public GameObject player;
    bool noticesPlayer;
    bool onCoolDown;
    public Vector3 minPos;
    public Vector3 maxPos;

    private Vector3 startposition;
    private bool isStandingStill = false;

    private MeshRenderer meshRenderer;

    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material alertMaterial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void Awake()
    {
        startposition = transform.position;
        meshRenderer = GetComponent<MeshRenderer>();
        enemyAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (noticesPlayer == true)
        {
            SetAlertState(true);
        }
        if (noticesPlayer == false)
        {
            SetAlertState(false);
        }


        // Only patrol when the enemy is not chasing or attacking the player
        if (!noticesPlayer)
        {
            enemyAgent.isStopped = false;

            if (!enemyAgent.pathPending && enemyAgent.remainingDistance <= 1f)
            {
                if (isStandingStill == false)
                {
                    StartCoroutine("standStill");
                }

            }

        }
    }
    public void SetAlertState(bool isAlert)
    {
        meshRenderer.material = isAlert ? alertMaterial : defaultMaterial;
    }
    private void OnTriggerStay(Collider player)
    {
        noticesPlayer = true;
        playerDistance = Vector3.Distance(enemyAgent.transform.position, playerPosition.position);
        if (playerDistance < attackDistance & player != null)
        {
            enemyAgent.isStopped = true;
            attackPlayer();
        }
        else
        {
            enemyAgent.isStopped = false;
            enemyAgent.destination = playerPosition.position;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        StartCoroutine("giveUpChasing");
    }


    public void attackPlayer()
    {
        if(onCoolDown == false)
        {
           playerhealth.OnTakeDamage(10);
        }
        
    }
    private void PickNewPatrolPoint()
    {
        // Pick a random point within a 10m circle around startposition
        Vector2 randomPoint = Random.insideUnitCircle * patrolRadius;
        Vector3 targetPoint = startposition + new Vector3(randomPoint.x, 0f, randomPoint.y);

        // Snap the point to the nearest walkable NavMesh surface
        if (NavMesh.SamplePosition(targetPoint, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
        {
            enemyAgent.SetDestination(hit.position);
        }
    }
    IEnumerator giveUpChasing()
    {
        yield return new WaitForSeconds(4f);
        noticesPlayer = false;
        enemyAgent.destination = startposition;
    }
    IEnumerator standStill() 
    {
        isStandingStill = true;
        yield return new WaitForSeconds(2f);
        PickNewPatrolPoint();
        isStandingStill = false;
    }
}
