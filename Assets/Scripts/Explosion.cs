using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float growthSpeed = 20f;

    void Update()
    {
        transform.localScale +=
            Vector3.one *
            growthSpeed *
            Time.deltaTime;

        Destroy(gameObject, 0.3f);
    }
}