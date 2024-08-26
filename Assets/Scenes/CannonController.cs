using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CannonController : MonoBehaviour
{
    public Slider horizontalSlider; // Slider para movimiento horizontal
    public Slider verticalSlider; // Slider para movimiento vertical
    public Transform cannonBase; // Parte del cañón que rota horizontalmente
    public Transform cannonBarrel; // Parte del cañón que rota verticalmente

    void Update()
    {
        // Rotar la base del cañón horizontalmente
        float horizontalRotation = horizontalSlider.value;
        cannonBase.localRotation = Quaternion.Euler(90, 0, -horizontalRotation);

        // Rotar el cañón verticalmente
        float verticalRotation = verticalSlider.value;
        cannonBarrel.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }
}
