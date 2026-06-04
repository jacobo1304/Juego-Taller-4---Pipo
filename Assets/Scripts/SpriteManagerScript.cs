using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteManagerScript : MonoBehaviour
{
    
    // Método público que se llamará desde el botón
    public void SelectBook(Sprite bookSprite)
    {
        DataManager.selectedBookSprite = bookSprite; // Asigna el sprite al DataManager
        DataManager.seleccionoLibro = true;
        if(DataManager.seleccionoLibro=true){
            Debug.Log("Seleccionó libro");
        }
        Debug.Log("Sprite seleccionado: " + bookSprite.name);

        // Aquí puedes agregar código para cargar la siguiente escena si es necesario
    }
}

