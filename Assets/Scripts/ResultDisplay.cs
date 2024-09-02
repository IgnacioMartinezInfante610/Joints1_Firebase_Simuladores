using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class ResultDisplay : MonoBehaviour
{
    public Text resultText; // Asigna este campo en el Inspector

    void Start()
    {
        var shotDataList = SimulationData.Instance.shotDataList;

        int totalShots = shotDataList.Count;
        int hits = shotDataList.Count(shot => shot.hitTarget);
        int misses = totalShots - hits;

        string result = $"Total Shots: {totalShots}\nHits: {hits}\nMisses: {misses}\n";

        result += "Hits:\n";
        foreach (var shot in shotDataList.Where(shot => shot.hitTarget))
        {
            result += $"Shot {shot.shotNumber}: X={shot.rotationX}, Y={shot.rotationY}\n";
        }

        result += "Misses:\n";
        foreach (var shot in shotDataList.Where(shot => !shot.hitTarget))
        {
            result += $"Shot {shot.shotNumber}: X={shot.rotationX}, Y={shot.rotationY}\n";
        }

        resultText.text = result;
    }
}
