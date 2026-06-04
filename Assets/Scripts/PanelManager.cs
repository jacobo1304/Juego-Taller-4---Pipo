using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelManager : MonoBehaviour
{
    public Button[] sectionButtons; // Asigna los botones de las secciones en el Inspector
    public GameObject[] sectionPanels;
    public GameObject[] barrasDeProgreso;
     public Image[] Candados; // Asigna la imagen que representa el botón habilitado
    public Sprite CandadoDesbloqueado; // Asigna el nuevo sprite a mostrar en botones habilitados
    public bool Bloqueado;
    private int nivelesCompletados;


    void Start()
    {
        // Cargar el progreso de niveles completados
        nivelesCompletados = PlayerPrefs.GetInt("NivelesCompletados", 0);
        Debug.Log("Niveles completados cargados: " + nivelesCompletados);
        UpdateButtonAccess(); // Actualizar acceso de botones al inicio
        if(nivelesCompletados!=0){
        barrasDeProgreso[nivelesCompletados-1].SetActive(false);
        }
            barrasDeProgreso[nivelesCompletados].SetActive(true);
    }

    public void OpenPanel(int panelIndex)
    {
        Debug.Log("Abriendo el panel con índice: " + panelIndex);
        sectionPanels[panelIndex].SetActive(true);
    }

    public void CompleteSection()
    {
        if (!Bloqueado){
 // Aumentar niveles completados y guardar en PlayerPrefs
        nivelesCompletados = Mathf.Min(nivelesCompletados + 1, sectionButtons.Length);
        PlayerPrefs.SetInt("NivelesCompletados", nivelesCompletados);
        PlayerPrefs.Save();
        
        Debug.Log("Sección completada. Niveles completados actualizados a: " + nivelesCompletados);
         
        UpdateButtonAccess();
        }
       
        
    }

    public void ResetProgress()
    {
        // Restablecer niveles completados a 0 y guardar en PlayerPrefs
        nivelesCompletados = 0;
        DataManager.galletas = 0;
        PlayerPrefs.SetInt("NivelesCompletados", nivelesCompletados);
        PlayerPrefs.Save();
        
        Debug.Log("Progreso reiniciado. Niveles completados actualizados a: " + nivelesCompletados);
        
        UpdateButtonAccess(); // Actualizar el estado de los botones
    }
    
public void SetNivelesCompletados(int nuevosNivelesCompletados)
{
    if (!Bloqueado){
nivelesCompletados = Mathf.Clamp(nuevosNivelesCompletados, 0, sectionButtons.Length);  // Asegúrate de que esté dentro del rango
    PlayerPrefs.SetInt("NivelesCompletados", nivelesCompletados);
    PlayerPrefs.Save();

    barrasDeProgreso[nivelesCompletados-1].SetActive(false);
    Debug.Log("Eliminando la barra de progreso: " + (nivelesCompletados-1));
    barrasDeProgreso[nivelesCompletados].SetActive(true);
    Debug.Log("Niveles completados actualizados externamente a: " + nivelesCompletados);

    UpdateButtonAccess(); // Actualizar el estado de los botones
    }
    
}
    private void UpdateButtonAccess()
    {
        Debug.Log("Actualizando acceso a los botones...");
        
        for (int i = 0; i < sectionButtons.Length; i++)
        {
            if (i <= nivelesCompletados)
            {
                sectionButtons[i].interactable = true;
               sectionButtons[i].image.color = new Color(0.949f, 0.647f, 0.192f);

                
                // Actualiza el sprite a enabledSprite si el botón está habilitado
                if (CandadoDesbloqueado != null)
                {
                    Candados[i].sprite = CandadoDesbloqueado;
                }
                

                
                
                Debug.Log("Botón " + i + " habilitado.");
            }
            else
            {
                sectionButtons[i].interactable = false;
                sectionButtons[i].image.color = new Color(0, 0, 0, 0.5f); // Color negro con transparencia
                Debug.Log("Botón " + i + " deshabilitado.");
            }
        }
    }
}

