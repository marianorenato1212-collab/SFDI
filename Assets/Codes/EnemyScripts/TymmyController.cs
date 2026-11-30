using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TymmyController : MonoBehaviour
{
    [SerializeField] GameObject acidPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 2f;

    float nextFireTime;

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        GameObject acid = Instantiate(
            acidPrefab,
            firePoint.position,
            firePoint.rotation
        );
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}

