using UnityEngine;
using TMPro;

public class ContadorBalas : MonoBehaviour
{
    public TMP_Text textoContador;

    private void Update()
    {
        GameObject[] balas = GameObject.FindGameObjectsWithTag("Bala");
        int contador = balas.Length;
        textoContador.text = contador.ToString();
    }
}
