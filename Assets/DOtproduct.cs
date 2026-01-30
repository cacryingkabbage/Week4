using UnityEngine;

public class DOtProduct : MonoBehaviour
{
    public Transform targetObject;
    public float speed;

    public void Update()
    {
        if (targetObject != null)
        {
            var directionVector = targetObject.position - transform.position;
            directionVector.Normalize();
            var dot = Vector3.Dot(transform.forward, directionVector);
            var angleVector = Mathf.Atan2(directionVector.x, directionVector.z) * Mathf.Rad2Deg;
            var targetRotation = Quaternion.AngleAxis(angleVector, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                targetRotation,
                Time.deltaTime * speed);

            Debug.Log($"Dot {dot} Angle {angleVector}");
        }
    }
}
