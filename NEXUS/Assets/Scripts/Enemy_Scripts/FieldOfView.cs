using System;
using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class FieldOfView : MonoBehaviour
{
    public float radius;
    [Range (0,360)]
    public float angle;

    public GameObject playerRef;

    public LayerMask targetMask;

    public LayerMask obstructionMask;

    public bool canSeePlayer;

    public float speed;

    private NavMeshAgent enemy;

    private Vector3 startPos;

    

    private void Start()
    {
        startPos = transform.position;
        enemy = GetComponent<NavMeshAgent>();
        playerRef = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine(FOVRoutine());
    }

    private void Update()
    {
        if (canSeePlayer == true)
        {
             enemy.SetDestination(playerRef.transform.position);

            WaitForSeconds wait = new WaitForSeconds(2f);
            
        }
        else
        {

            enemy.SetDestination(startPos);
            if (transform.position == startPos)
            {
                enemy.ResetPath();
            }
        }
    }
    private IEnumerator FOVRoutine()
    {
        float delay = 0.2f;
        WaitForSeconds wait = new WaitForSeconds(delay);
        while (true)
        {
            yield return wait;
            fieldOfViewCheck();

        }
    }

    private void fieldOfViewCheck()
    {
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);
        
        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask))
                {
                    canSeePlayer = true;
                    
                }
                else
                {
                    canSeePlayer = false;
                }
                   
            }
            else
            {
                canSeePlayer = false;   
            }
        }
        else if (canSeePlayer)
        {
            canSeePlayer = false;
        }
    }
}
