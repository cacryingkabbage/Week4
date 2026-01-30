using UnityEngine;

public enum LerpType { Quadratic, Cubic }

public class EnemyMover : MonoBehaviour
{
    public Transform start;
    public Transform end;
    public float duration = 5f;
    public LerpType lerpType;

    float t;

    void Update()
    {
        t += Time.deltaTime / duration;

        float easedT = lerpType == LerpType.Quadratic
            ? t * t
            : t * t * t;

        transform.position = Vector3.Lerp(start.position, end.position, easedT);

        if (t >= 1f)
        {
            GameManager.Instance.Player.TakeDamage(1);
            Destroy(gameObject);
        }
    }

    public void Die()
    {
        CoinManager.Instance.SpawnCoins(transform.position);
        Destroy(gameObject);
    }
}
