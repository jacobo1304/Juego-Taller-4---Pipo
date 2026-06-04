using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Singleton del GameManager
    public static GameManager Instance;

    // Variable para almacenar el Sprite del libro seleccionado
    public Sprite selectedBookSprite;

    private void Awake()
    {
        // Configurar Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

         
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Método para cargar una escena por nombre
   

    // Método para seleccionar un libro
    public void SelectBook(Sprite bookSprite)
    {
        selectedBookSprite = bookSprite; // Almacena el libro seleccionado
       
    }

    // Método para salir de la aplicación
   
  

   
}
