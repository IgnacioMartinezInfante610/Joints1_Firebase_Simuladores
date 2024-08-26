using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    public GameObject bulletPrefab; // Prefab de la bala
    public Transform firePoint; // Punto de origen del disparo
    public float bulletSpeed = 20f; // Velocidad de la bala

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Detecta si se presiona el botón izquierdo del mous
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Instancia la bala en el punto de disparo
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Aplica fuerza a la bala para que se mueva
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.velocity = firePoint.forward * bulletSpeed;

        Destroy(bullet, 5f);
    }
}
