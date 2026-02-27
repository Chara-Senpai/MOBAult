using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float directionChangeTime = 2f;
    public float groundCheckDistance = 1.2f;
    public LayerMask groundLayer;

    private Vector3 moveDirection;
    private float timer;
    private Stunnable stunnable;

    // Start is called before the first frame update
    void Start()
    {
        stunnable = GetComponent<Stunnable>();
        PickNewDirection();
    }

    // Update is called once per frame
    void Update()
    {
        if (stunnable != null && stunnable.IsStunned)
            return;

        timer += Time.deltaTime;
        if (timer >= directionChangeTime)
        {
            PickNewDirection();
        }

        // Check ground ahead
        Vector3 origin = transform.position + moveDirection.normalized * 0.5f;
        if (!Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayer))
        {
            PickNewDirection();
            return;
        }

        // Move
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
    }

    void PickNewDirection()
    {
        timer = 0f;

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        moveDirection = new Vector3(randomDir.x, 0f, randomDir.y);
    }
}
