using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenemanagerScript : MonoBehaviour
{
    // Start is called before the first frame update
      public GameObject advertenciaPanel;
      public GameObject botonFantasia;
      public GameObject botonAnimales;
      public GameObject botonAventura;
      public GameObject botonMisterio;
      public GameObject pipo;

    public void LoadSceneByName(string sceneName)
    {
        
        SceneManager.LoadScene(sceneName);
        Debug.Log("Cargando la escena: " + sceneName);
    }
    
      public void CargarCategoria(string sceneName)
    {
        GameObject boton =  botonFantasia;
        switch (sceneName) 
        {
            case "SceneFantasia": boton = botonFantasia; break;
            case "SceneAnimales": boton = botonAnimales; break;
            case "SceneAventura": boton = botonAventura; break;
            case "SceneMisterio": boton = botonMisterio; break;
        }
        Debug.Log("Estado de seleccion: " + DataManager.seleccionoLibro);
        if (DataManager.seleccionoLibro!=true){
            SceneManager.LoadScene(sceneName);
            Debug.Log("Cargando la escena: " + sceneName);
        }
        else{
            Debug.Log("Cuidado, ya seleccionaste libro");
              advertenciaPanel.SetActive(true);
              boton.SetActive(true);
              pipo.SetActive(false);
        }
      
    }
    
     public void QuitApplication()
    {
        Application.Quit();
        Debug.Log("La aplicación ha sido cerrada.");
    }

    
}
