using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class rewardManager : MonoBehaviour
{
    public TextMeshProUGUI galletasTexto; // Asigna este TextMeshProUGUI desde el Inspector
    public GameObject BotonObtenerRecompensa;
    // Start is called before the first frame update
    void Start()
    {
       
        ActualizarTextoGalletas();
    }

    // Update is called once per frame
    void Update()
    {
        // Si necesitas que el texto se actualice constantemente
        // puedes descomentar esta línea:
        // ActualizarTextoGalletas();
    }

    // Método público para aumentar galletas
    public void AumentarGalletas()
    {
        DataManager.galletas += 5;
        ActualizarTextoGalletas(); // Actualiza el texto después de cambiar el valor
        Debug.Log("Galletas: " + DataManager.galletas);
    }

    // Método privado para actualizar el texto del TMP
    private void ActualizarTextoGalletas()
    {
        if (galletasTexto != null)
        {
            galletasTexto.text = "Galletas: " + DataManager.galletas.ToString();
        }
        if (DataManager.galletas>=10){
            BotonObtenerRecompensa.SetActive(true);
        }
    }
}
