using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public ShotData shotData;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target")) // Asegúrate de que tus blancos tengan la etiqueta "Target"
        {
            shotData.hitTarget = true; // Marcar el disparo como exitoso
        }
    }
}
