using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class GuardAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    private GameObject currentTarget;
    
    [Header("Settings")]
    public string visitorTag = "Visitor";
    public float stopDistance = 3.0f;
    public float checkDuration = 3.0f;
    public float rotationSpeed = 5.0f;

    private bool isLogicPaused = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        agent.stoppingDistance = stopDistance;
        SelectNewTarget();
    }

    void Update()
    {
        if (isLogicPaused) return;

        if (currentTarget == null)
        {
            animator.SetBool("IsWalking", false);
            SelectNewTarget();
            return;
        }

        agent.SetDestination(currentTarget.transform.position);
        animator.SetBool("IsWalking", true);

        if (!agent.pathPending && agent.remainingDistance <= stopDistance)
        {
            StartCoroutine(CheckVisitor());
        }
    }

    IEnumerator CheckVisitor()
    {
        isLogicPaused = true;
        agent.isStopped = true;
        
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsChecking", true);

        float elapsed = 0f;
        while (elapsed < checkDuration)
        {
            if (currentTarget != null)
            {
                Vector3 direction = (currentTarget.transform.position - transform.position).normalized;
                direction.y = 0; 
                if (direction != Vector3.zero)
                {
                    Quaternion lookRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
                }
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        animator.SetBool("IsChecking", false);
        
        agent.isStopped = false;
        isLogicPaused = false;
        SelectNewTarget();
    }

    void SelectNewTarget()
    {
        GameObject[] visitors = GameObject.FindGameObjectsWithTag(visitorTag);
        if (visitors.Length > 0)
        {
            currentTarget = visitors[Random.Range(0, visitors.Length)];
        }
        else
        {
            currentTarget = null;
        }
    }
}
