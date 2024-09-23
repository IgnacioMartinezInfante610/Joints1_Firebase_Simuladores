using Proyecto26; // Librería para conectar a Firebase
using System;
using System.Collections.Generic;
using UnityEngine;

public class DataTraker : MonoBehaviour
{
    private readonly string baseUrl = "https://joints-simuladores-default-rtdb.firebaseio.com/";
    private readonly string environment = "simulacion";

    [Serializable]
    public class SimulationResult
    {
        public int totalShots; // Total de disparos
        public int hits;       // Total de aciertos
        public int misses;     // Total de fallos
        public ShotData[] shots; // Datos de cada disparo
    }

    [Serializable]
    public class ShotData
    {
        public int shotNumber; // Número de disparo
        public float cannonRotationX; // Rotación X del cañón
        public float cannonRotationY; // Rotación Y del cañón
        public bool hitTarget; // Si acertó o no
    }

    private string BuildURL()
    {
        return baseUrl + "/" + environment + ".json"; // URL para la base de datos Firebase
    }

    // Método para enviar los datos de la simulación a Firebase
    public void SendSimulationData(List<ShotData> shotDataList)
    {
        // Calculamos aciertos y fallos
        int totalShots = shotDataList.Count;
        int hits = 0;
        foreach (var shot in shotDataList)
        {
            if (shot.hitTarget)
            {
                hits++;
            }
        }
        int misses = totalShots - hits;

        // Creamos los datos de la simulación
        SimulationResult result = new SimulationResult
        {
            totalShots = totalShots,
            hits = hits,
            misses = misses,
            shots = shotDataList.ToArray() // Convertimos la lista a array
        };

        // Enviamos los datos a Firebase
        RestClient.Put(BuildURL(), result, PutCallback);
    }

    // Callback para cuando la solicitud PUT sea exitosa o falle
    private void PutCallback(RequestException exception, ResponseHelper response)
    {
        if (exception == null)
        {
            Debug.Log("Datos enviados correctamente: " + response.Text);
        }
        else
        {
            Debug.LogError("Error al enviar datos: " + exception.Message);
        }
    }
}