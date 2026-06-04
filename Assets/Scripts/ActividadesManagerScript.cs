using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ActividadesManagerScript : MonoBehaviour
{
    public GameObject botonActividades;
    void Start()
    {
        if (DataManager.seleccionoLibro==false){
            botonActividades.SetActive(false);
        }
        else if (DataManager.seleccionoLibro==true){
            botonActividades.SetActive(true);
        }
    
    }

    public void irActividad()
    {
   
 if (DataManager.selectedBookSprite !=null){
            SceneManager.LoadScene(DataManager.selectedBookSprite.name);
            Debug.Log("Yendo a la escena: " + DataManager.selectedBookSprite.name);
        }
        else {
            Debug.Log("No hay libro");
        }
        
       
        
    }

    // Update is called once per frame

}
