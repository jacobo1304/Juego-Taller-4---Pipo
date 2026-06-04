using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class processManagerScript : MonoBehaviour
{
    public void ResetearProgreso()
    {
        PlayerPrefs.SetInt("NivelesCompletados", 0);
        PlayerPrefs.Save();
        Debug.Log("Progreso reiniciado en esta escena.");
    }
}
