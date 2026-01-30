using UnityEngine;

public class Coin : MonoBehaviour
{
    public float speed = 5f;
    RectTransform target;

    public void Init(RectTransform uiTarget)
    {
        target = uiTarget;
    }

    void Update()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            target.position,
            Time.deltaTime * speed
        );

        if (Vector3.Distance(transform.position, target.position) < 10f)
        {
            CoinManager.Instance.AddCoins(1);
            Destroy(gameObject);
        }
    }
}

