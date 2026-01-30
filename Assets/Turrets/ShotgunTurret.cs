using UnityEngine;

public class ShotgunTurret : TurretBase
{
    public int pellets = 5;
    public float spreadAngle = 10f;

    protected override void TryFire(Vector3 direction)
    {
        float dot = Vector3.Dot(transform.forward, direction);

        if (dot > 0.8f && fireTimer >= fireRate)
        {
            fireTimer = 0f;

            for (int i = 0; i < pellets; i++)
            {
                float angle = Random.Range(-spreadAngle, spreadAngle);
                Vector3 spreadDir = Quaternion.Euler(0, angle, 0) * transform.forward;

                if (Physics.Raycast(transform.position, spreadDir, out RaycastHit hit, range))
                {
                    if (hit.transform.CompareTag("Player"))
                        hit.transform.GetComponent<PlayerHealth>().Hit();
                }
            }
        }
    }
}

