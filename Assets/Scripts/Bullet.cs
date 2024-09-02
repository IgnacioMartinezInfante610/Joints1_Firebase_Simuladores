using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        // Verifica si la bala impactó un objetivo
        if (collision.gameObject.CompareTag("Target"))
        {
            // Encuentra el último ShotData registrado y actualiza el estado de hitTarget
            ShotData lastShot = SimulationData.Instance.shotDataList[SimulationData.Instance.shotDataList.Count - 1];
            lastShot.hitTarget = true;
        }

        // Destruir la bala después de la colisión
        Destroy(gameObject, 5f);
    }
}