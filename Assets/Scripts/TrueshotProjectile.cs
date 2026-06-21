using UnityEngine;

public class TrueshotProjectile : MonoBehaviour
{
    public float speed = 40f;
    public GameObject explosionPrefab;

    void Update()
    {
        transform.position +=
            transform.forward *
            speed *
            Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        Instantiate(
            explosionPrefab,
            transform.position,
            Quaternion.identity
        );

        Destroy(gameObject);
    }
}