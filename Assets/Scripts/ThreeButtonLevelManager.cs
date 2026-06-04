using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThreeButtonLevelManager : MonoBehaviour
{

    public Button button1;  // Primer botón
    public Button button2;  // Segundo botón
    public Button button3;  // Tercer botón
    public Button continueButton; // Botón de continuar
    public GameObject objetoEsconder;  // Panel principal
    public GameObject objetoMostrar;
    public GameObject tuPuedes;
    public GameObject muyBien;
    public bool seccion2;
    public GameObject panelRecompensa;
    public bool primeraPregunta;
    public int BotonCorrecto=2;
    private PanelManager panelManager;

    

    private bool isCorrectButtonPressed = false; // Bandera para verificar si se presionó el botón correcto

    void Start()
    {
          panelManager = FindObjectOfType<PanelManager>();

       
        button1.onClick.AddListener(() => OnButtonPressed(1));
        button2.onClick.AddListener(() => OnButtonPressed(2));
        button3.onClick.AddListener(() => OnButtonPressed(3));
        continueButton.onClick.AddListener(GoToNextPanel);

        continueButton.gameObject.SetActive(false);  // Desactivar el botón de continuar al inicio
    }

    void OnButtonPressed(int buttonNumber)
    {
        // Comprobar si el botón presionado es el correcto (por ejemplo, el botón 2)
        if (buttonNumber == BotonCorrecto)
        {
            isCorrectButtonPressed = true;  // Marcar que se presionó el botón correcto
           
        }
        else{
            isCorrectButtonPressed = false;
        }
         continueButton.gameObject.SetActive(true);  // Activar el botón de continuar
         Debug.Log("Activando boton continuar");

       
    }

   
   public void GoToNextPanel()
    {
        if(primeraPregunta){
            if(isCorrectButtonPressed){
                objetoEsconder.SetActive(false);
                objetoMostrar.SetActive(true);
                muyBien.SetActive(true);
                Debug.Log("Pasando a la siguiente pregunta");
            }
            else{
                    Debug.Log("Debes presionar el botón correcto para continuar.");
            tuPuedes.SetActive(true);
            continueButton.gameObject.SetActive(false);
            }
        }
        else{
         if (isCorrectButtonPressed)
        {
            objetoEsconder.SetActive(false);  // Oculta el panel principal
            panelRecompensa.SetActive(true);
            
             if (panelManager != null && !seccion2)
        {
            // Llama a SetNivelesCompletados con el nuevo valor
            panelManager.SetNivelesCompletados(1);  // Por ejemplo, establece niveles completados a 2
        }
        
        else
        {
            Debug.Log("No se encontró PanelManager en la escena.");
        }
        
        
        }
        else
        {
            // Si se presionó un botón incorrecto, no hacer nada o mostrar un mensaje
            Debug.Log("Debes presionar el botón correcto para continuar.");
            tuPuedes.SetActive(true);
            continueButton.gameObject.SetActive(false);
            
        }
        }
       
    }
}
