using UnityEngine;

public abstract class TurretBase : MonoBehaviour
{
    public Transform player;
    public float range = 10f;
    public float fireRate = 1f;
    public float turnSpeed = 120f;

    protected float fireTimer;

    protected virtual void Update()
    {
        if (GameManager.Instance.GameOver) return;

        Vector3 dir = player.position - transform.position;
        float distance = dir.magnitude;

        if (distance > range) return;

        dir.Normalize();

        // Rotate toward player
        float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        Quaternion targetRot = Quaternion.AngleAxis(angle, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            turnSpeed * Time.deltaTime
        );

        fireTimer += Time.deltaTime;
        TryFire(dir);
    }

    protected abstract void TryFire(Vector3 direction);
}
