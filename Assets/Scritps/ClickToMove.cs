using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMove : MonoBehaviour
{
    public float moveSpeed = 5f;       
    private float originalSpeed;       
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        originalSpeed = moveSpeed;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                agent.SetDestination(hit.point);
            }
        }
    }

    public void BoostSpeed(float multiplier)
    {
        agent.speed = originalSpeed * multiplier;
    }

    public void RestoreSpeed()
    {
        agent.speed = originalSpeed;
    }
}