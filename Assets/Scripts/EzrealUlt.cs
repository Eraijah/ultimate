using UnityEngine;
using System.Collections;

public class EzrealUlt : MonoBehaviour
{
    public GameObject ultPrefab;
    public Transform firePoint;
    public CameraShake cameraShake;

    public float chargeTime = 1f;

    bool casting;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            if(!casting)
            {
                StartCoroutine(CastUlt());
            }
        }
    }

    IEnumerator CastUlt()
    {
        casting = true;

        Debug.Log("Charging");

        yield return new WaitForSeconds(chargeTime);

        // Shake camera before firing
        StartCoroutine(cameraShake.Shake(0.15f, 0.15f));

        Instantiate(
            ultPrefab,
            firePoint.position,
            firePoint.rotation
        );

        casting = false;
    }
}