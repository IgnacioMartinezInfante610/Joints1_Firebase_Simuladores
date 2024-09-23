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
            List<DataTraker.ShotData> shotDataList = SimulationData.Instance.shotDataList;

            if (shotDataList != null && shotDataList.Count > 0)
            {
                DataTraker.ShotData lastShot = shotDataList[shotDataList.Count - 1];
                lastShot.hitTarget = true;
            }
            else
            {
                Debug.LogError("shotDataList está vacío o es null");
            }
        }
    }
}