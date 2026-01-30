using UnityEngine;


public class FlameTurret : TurretBase
{
    public float coneAngle = 0.7f; // smaller = tighter cone

    protected override void TryFire(Vector3 direction)
    {
        float dot = Vector3.Dot(transform.forward, direction);

        if (dot > coneAngle && fireTimer >= fireRate)
        {
            fireTimer = 0f;
            Debug.Log("?? Flame damage!");

            player.GetComponent<PlayerHealth>().Hit();
        }
    }
}
