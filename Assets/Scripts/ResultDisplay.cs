using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using System.Collections.Generic;

public class ResultDisplay : MonoBehaviour
{
    public TextMeshProUGUI hitsText; // Asigna este campo en el Inspector
    public TextMeshProUGUI missesText; // Asigna este campo en el Inspector

    void Start()
    {
        // Recuperamos la lista desde SimulationData
        List<DataTraker.ShotData> shotDataList = SimulationData.Instance.shotDataList;

        int totalShots = shotDataList.Count;
        int hits = shotDataList.Count(shot => shot.hitTarget);
        int misses = totalShots - hits;

        string hitsResult = $"Total Shots: {totalShots}\nHits: {hits}\n";
        string missesResult = $"Misses: {misses}\n";

        hitsResult += "Hits:\n";
        foreach (var shot in shotDataList.Where(shot => shot.hitTarget))
        {
            hitsResult += $"Shot {shot.shotNumber}: X={shot.cannonRotationX}, Y={shot.cannonRotationY}\n";
        }

        missesResult += "Misses:\n";
        foreach (var shot in shotDataList.Where(shot => !shot.hitTarget))
        {
            missesResult += $"Shot {shot.shotNumber}: X={shot.cannonRotationX}, Y={shot.cannonRotationY}\n";
        }

        hitsText.text = hitsResult;
        missesText.text = missesResult;

        DataTraker dataTraker = FindObjectOfType<DataTraker>();

        if (dataTraker != null)
        {
            // Enviar los datos a Firebase
            dataTraker.SendSimulationData(shotDataList);
        }
        else
        {
            Debug.LogError("DataTraker no encontrado en la escena.");
        }
    }
}