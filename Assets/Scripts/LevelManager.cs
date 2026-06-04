using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class LevelManager : MonoBehaviour
{
    public Button button1;
    public Button button2;
    public Button button3;
    public Button continueButton;  // Botón de continuar

    public TMP_Text text1;
    public TMP_Text text2;
    public TMP_Text text3;
    public GameObject tuPuedes;  // Texto para mostrar el mensaje
    public GameObject muyBien;
    public GameObject panelActual;  // Panel principal
    public GameObject panelSiguiente;  // Panel de nivel completado
    
    private int[] correctOrder = { 3, 1, 2 };
    private int currentStep = 0;

    void Start()
    {
        button1.onClick.AddListener(() => OnButtonPressed(1));
        button2.onClick.AddListener(() => OnButtonPressed(2));
        button3.onClick.AddListener(() => OnButtonPressed(3));
        continueButton.onClick.AddListener(CheckAnswer); // Asegúrate de que este método se llame al presionar el botón

        continueButton.gameObject.SetActive(false);  // Desactivar el botón de continuar al inicio
        tuPuedes.SetActive(false);  // Desactivar el mensaje al inicio
    }

    void OnButtonPressed(int buttonNumber)
    {
        if (currentStep < correctOrder.Length)
        {
            // Asigna el número correspondiente al texto
            switch (buttonNumber)
            {
                case 1:
                    text1.text = (currentStep + 1).ToString();
                    break;
                case 2:
                    text2.text = (currentStep + 1).ToString();
                    break;
                case 3:
                    text3.text = (currentStep + 1).ToString();
                    break;
            }

            currentStep++;

            // Mostrar el botón de continuar después de presionar el tercer botón
            if (currentStep == correctOrder.Length)
            {
                continueButton.gameObject.SetActive(true);  // Activar el botón de continuar
                tuPuedes.SetActive(false);  // Ocultar mensaje de error
            }
        }
    }

    public void CheckAnswer()  // Cambiado a público
    {
        if (IsCorrectOrder())
        {
           muyBien.SetActive(true);
            Debug.Log("¡Nivel completado!");
            ShowCompletedPanel();
        }
        else
        {
            // Si la respuesta es incorrecta, mostrar un mensaje de error
            
           tuPuedes.SetActive(true);  // Mostrar mensaje
            ResetLevel();
        }
    }

    bool IsCorrectOrder()
    {
        // Comprueba si el orden es correcto
        return text1.text == "2" && text2.text == "1" && text3.text == "3";
    }

    void ResetLevel()
    {
        currentStep = 0;
        text1.text = "";
        text2.text = "";
        text3.text = "";
        continueButton.gameObject.SetActive(false);  // Desactivar el botón de continuar
    }

    void ShowCompletedPanel()
    {
        panelActual.SetActive(false);  // Oculta el panel principal
        panelSiguiente.SetActive(true);  // Muestra el panel de nivel completado
    }
}