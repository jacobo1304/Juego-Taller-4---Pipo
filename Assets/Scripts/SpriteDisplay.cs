using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SpriteDisplay : MonoBehaviour
{
    // Start is called before the first frame update

    public Image displayImage; // Asigna la imagen en el inspector

    private void Start()
    {
        // Comprueba si hay un sprite seleccionado
        if (DataManager.selectedBookSprite != null)
        {
            displayImage.sprite = DataManager.selectedBookSprite; // Asigna el sprite a la imagen
            Debug.Log("Sprite mostrado: " + DataManager.selectedBookSprite.name);
        }
        else
        {
            Debug.LogWarning("No se ha seleccionado ningún sprite.");
        }
    }


}
