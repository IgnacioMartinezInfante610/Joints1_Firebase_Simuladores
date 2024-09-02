using DroneExplorer;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    public List<ShotData> shotDataList = new List<ShotData>(); // Lista para almacenar datos de disparo
    private int shotCount = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.Q)) // Finalizar la simulación
        {
            EndSimulation();
        }
    }

    void Shoot()
    {
        shotCount++;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.velocity = firePoint.forward * bulletSpeed;
        Destroy(bullet, 5f);

        // Almacenar la información del disparo
        ShotData shotData = new ShotData();
        shotData.shotNumber = shotCount;
        shotData.hitTarget = false; // Por defecto, el disparo no impacta
        shotData.rotationX = firePoint.eulerAngles.x;
        shotData.rotationY = firePoint.eulerAngles.y;
        shotDataList.Add(shotData);

        // Pasar la información de impacto a la bala
        bullet.GetComponent<Bullet>().shotData = shotData;
    }

    void EndSimulation()
    {
        // Guardar los datos de disparo en alguna clase que persista en la siguiente escena
        SimulationData.Instance.shotDataList = shotDataList;

        // Cambiar a la escena de resultados
        UnityEngine.SceneManagement.SceneManager.LoadScene("ResultScene");
    }
}
