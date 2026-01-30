using UnityEngine;


public class SniperTurret : TurretBase
{
    public float precision = 0.98f;

    protected override void TryFire(Vector3 direction)
    {
        float dot = Vector3.Dot(transform.forward, direction);

        if (dot > precision && fireTimer >= fireRate)
        {
            fireTimer = 0f;
            Debug.Log("?? Sniper shot!");

            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, range))
            {
                if (hit.transform.CompareTag("Player"))
                {
                    hit.transform.GetComponent<PlayerHealth>().Hit();
                }
            }
        }
    }
}

