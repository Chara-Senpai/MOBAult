using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chronoshpere : MonoBehaviour
{
    public float radius = 5f;
    public float ChronoDuration = 5f;
    public LayerMask enemyLayer;

    public Transform radiusVisual;
    public ClickToMove playerMove;
    public float speedMultiplier = 2f;

    private float originalSpeed;
    private bool isActive;
    private bool isSpeedBoosted = false;

    void Start()
    {
        UpdateRadiusVisual();

        if (radiusVisual != null)
            radiusVisual.gameObject.SetActive(false);

        if (playerMove != null)
            originalSpeed = playerMove.moveSpeed;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && !isActive)
        {
            ActivateChronoshpere();
        }

        if (isActive)
        {
            FreezeEnemiesInside();
            HandlePlayerSpeedInsideRadius();
        }
    }

    void ActivateChronoshpere()
    {
        isActive = true;

        if (radiusVisual != null)
            radiusVisual.gameObject.SetActive(true);

        StartCoroutine(ChronoRoutine());
    }

    void FreezeEnemiesInside()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, enemyLayer);

        foreach (Collider hit in hits)
        {
            Stunnable stunnable = hit.GetComponent<Stunnable>();
            if (stunnable != null && !stunnable.IsStunned)
            {
                stunnable.Stun(ChronoDuration);
            }
        }
    }

    void HandlePlayerSpeedInsideRadius()
    {
        float distance = Vector3.Distance(playerMove.transform.position, transform.position);

        if (distance <= radius)
        {
            if (!isSpeedBoosted)
            {
                playerMove.BoostSpeed(speedMultiplier);
                isSpeedBoosted = true;
            }
        }
        else
        {
            if (isSpeedBoosted)
            {
                playerMove.RestoreSpeed();
                isSpeedBoosted = false;
            }
        }
    }

    IEnumerator ChronoRoutine()
    {
        yield return new WaitForSeconds(ChronoDuration);

        DeactivateChronosphere();
    }

    void DeactivateChronosphere()
    {
        if (radiusVisual != null)
            radiusVisual.gameObject.SetActive(false);

        if (isSpeedBoosted && playerMove != null)
        {
            playerMove.RestoreSpeed();
            isSpeedBoosted = false;
        }

        isActive = false;
    }

    void UpdateRadiusVisual()
    {
        if (radiusVisual != null)
            radiusVisual.localScale = new Vector3(radius * 2f, 0.02f, radius * 2f);
    }
}