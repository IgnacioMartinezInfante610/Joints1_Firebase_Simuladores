using DroneExplorer;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;

    private int shotCount = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            EndSimulation();
        }
    }

    void Shoot()
    {
        // Instancia la bala en el punto de disparo
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Aplica fuerza a la bala para que se mueva
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.velocity = firePoint.forward * bulletSpeed;

        // Agrega los datos del disparo a la lista en SimulationData
        DataTraker.ShotData newShotData = new DataTraker.ShotData
        {
            cannonRotationX = firePoint.rotation.eulerAngles.x,
            cannonRotationY = firePoint.rotation.eulerAngles.y,
            hitTarget = false, // Por ahora, se marca como no acertado
            shotNumber = ++shotCount
        };

        // Agrega el dato a la lista
        SimulationData.Instance.shotDataList.Add(newShotData);

        Destroy(bullet, 5f);
    }

    void EndSimulation()
    {
        // Cambiar a la escena de resultados
        UnityEngine.SceneManagement.SceneManager.LoadScene("ResultScene");
    }
}