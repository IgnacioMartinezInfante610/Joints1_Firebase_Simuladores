using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationData : MonoBehaviour
{
    public static SimulationData Instance;

    public List<DataTraker.ShotData> shotDataList; // Asegúrate de que el tipo sea List<DataTraker.ShotData>

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);

        // Inicializar la lista si no ha sido asignada
        if (shotDataList == null)
        {
            shotDataList = new List<DataTraker.ShotData>();
        }
    }
}


