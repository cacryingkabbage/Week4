using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TurretRange : MonoBehaviour
{
    public float radius = 10f;
    public int segments = 40;

    void Start()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        lr.loop = true;
        lr.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2 / segments;
            Vector3 pos = new Vector3(
                Mathf.Sin(angle) * radius,
                0.1f,
                Mathf.Cos(angle) * radius
            );
            lr.SetPosition(i, transform.position + pos);
        }
    }
}
