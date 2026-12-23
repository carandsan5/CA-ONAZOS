using UnityEngine;
using UnityEngine.Rendering;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Transform cruceta;
    public float velocidadCruceta = 5f;
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = 1f;
    public float maxY = 6f;

    public GameObject prefabBala;
    public Transform puntoDisparo;
    public float velocidadDisparo = 5f;

    public GameObject prefabDiana;
    //public Transform[] posiciones;

    public Transform centroDianas;
    public float limiteX = 4f;
    public float limiteY = 2f;
    private GameObject dianaActual;

    private int contadorBalas = 0;
    public TMP_Text textoBalas;

    private int dianasAcertadas = 0;
    public TMP_Text textoDianas;

    public float potenciaMinima = 50f;
    public float potenciaMaxima = 100f;
    private bool estaCargado = false;
    public float velocidadCarga = 90f;
    public TMP_Text textoPotencia;

    public Slider slider;

    public float tiempo = 20f;
    public float tiempoPorDiana = 3f;
    public TMP_Text textoTiempo;
    public GameObject botonFuego;
    private bool partidaTerminada = false;
    public GameObject panelResultados;
    public TMP_Text textoResultados;

    private void Start()
    {
        textoBalas.text = "Balas: " + contadorBalas.ToString();
        textoDianas.text = "Dianas: " + dianasAcertadas.ToString();
        GenerarDiana();
    }

    private void Update()
    {
        if (partidaTerminada) return;

        tiempo -= Time.deltaTime;
        if (tiempo <= 0f)
        {
            tiempo = 0f;
            TerminarPartida();
        }
        textoTiempo.text = Mathf.CeilToInt(tiempo).ToString();
        if (Input.GetKey(KeyCode.W))
        {
            cruceta.Translate(Vector3.up * velocidadCruceta * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.S))
        {
            cruceta.Translate(Vector3.down * velocidadCruceta * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.D))
        {
            cruceta.Translate(Vector3.right * velocidadCruceta * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.A)) 
        {
            cruceta.Translate(Vector3.left * velocidadCruceta * Time.deltaTime, Space.World);
        }

        Vector3 posicion = cruceta.position;
        posicion.x = Mathf.Clamp(posicion.x, minX, maxX);
        posicion.y = Mathf.Clamp(posicion.y, minY, maxY);
        cruceta.position = posicion;

        if (estaCargado == true)
        {
            velocidadDisparo += velocidadCarga * Time.deltaTime;
            velocidadDisparo = Mathf.Clamp(velocidadDisparo, potenciaMinima, potenciaMaxima);
        }
        textoPotencia.text = "Potencia: " + velocidadDisparo.ToString("F1");

        slider.value = velocidadDisparo;
    }

    public void Disparar()
    {
        if (partidaTerminada) return;
        GameObject instancia = Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
        Vector3 direccion = (cruceta.position - puntoDisparo.position).normalized;
        Rigidbody rb = instancia.GetComponent<Rigidbody>();
        rb.AddForce(velocidadDisparo * direccion, ForceMode.VelocityChange);
        contadorBalas++;
        textoBalas.text = "Balas: " + contadorBalas.ToString();
    }

    public void GenerarDiana()
    {
        if (partidaTerminada) return;
        Vector3 posicion = centroDianas.position + new Vector3(
        Random.Range(-limiteX, limiteX),
        Random.Range(-limiteY, limiteY),
        0f);

        dianaActual = Instantiate(prefabDiana, posicion, prefabDiana.transform.rotation);
    }

    public void ContarDiana()
    {
        if (partidaTerminada) return;
        tiempo += tiempoPorDiana;
        dianasAcertadas++;
        textoDianas.text = "Dianas: " + dianasAcertadas.ToString();
    }

    public void EmpezarCarga()
    {
        if (partidaTerminada) return;
        velocidadDisparo = potenciaMinima;
        estaCargado = true;
    }

    public void TerminarCarga()
    {
        if (partidaTerminada) return;
        estaCargado = false;
        Disparar();
    }

    private void TerminarPartida()
    {
        partidaTerminada = true;
        estaCargado = false;
        botonFuego.SetActive(false);
        cruceta.gameObject.SetActive(false);
        Destroy(dianaActual);
        MostrarResultados();
    }

    private void MostrarResultados()
    {
        float precision = 0f;
        if (contadorBalas > 0)
        {
            precision = (float)dianasAcertadas / contadorBalas * 100f;
        }

        string resultado = "DERROTA";
        if (dianasAcertadas > 10 && precision > 50f)
        {
            resultado = "¡VICTORIA!";
        }

        textoResultados.text = resultado +
            "\nBalas: " + contadorBalas +
            "\nDianas: " + dianasAcertadas +
            "\nPrecisión: " + precision.ToString("F1") + " %";

        panelResultados.SetActive(true);
    }
}
