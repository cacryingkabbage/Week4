using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public EnemyMover enemyPrefab;
    public Transform endPoint;
    public float spawnRate = 2f;
    public LerpType lerpType;

    float timer;

    void Update()
    {
        if (GameManager.Instance.GameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        EnemyMover enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        enemy.start = transform;
        enemy.end = endPoint;
        enemy.lerpType = lerpType;
    }
}
