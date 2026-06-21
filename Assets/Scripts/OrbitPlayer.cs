using UnityEngine;

public class OrbitPlayer : MonoBehaviour
{
    public Transform target;

    public float radius = 2f;
    public float speed = 180f;

    float angle;

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x =
            Mathf.Cos(angle * Mathf.Deg2Rad)
            * radius;

        float z =
            Mathf.Sin(angle * Mathf.Deg2Rad)
            * radius;

        transform.position =
            target.position +
            new Vector3(x, 1, z);
    }
}