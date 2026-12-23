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
    public Transform[] posiciones;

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

    private void Start()
    {
        textoBalas.text = "Balas: " + contadorBalas.ToString();
        textoDianas.text = "Dianas: " + dianasAcertadas.ToString();
    }

    private void Update()
    {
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
        GameObject instancia = Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
        Vector3 direccion = (cruceta.position - puntoDisparo.position).normalized;
        Rigidbody rb = instancia.GetComponent<Rigidbody>();
        rb.AddForce(velocidadDisparo * direccion, ForceMode.VelocityChange);
        contadorBalas++;
        textoBalas.text = "Balas: " + contadorBalas.ToString();
    }

    public void GenerarDiana()
    {
        int indice = Random.Range(0, posiciones.Length);
        Transform posicionElegida = posiciones[indice];
        Instantiate(prefabDiana, posicionElegida.position, posicionElegida.rotation);
    }

    public void ContarDiana()
    {
        dianasAcertadas++;
        textoDianas.text = "Dianas: " + dianasAcertadas.ToString();
    }

    public void EmpezarCarga()
    {
        velocidadDisparo = potenciaMinima;
        estaCargado = true;
    }

    public void TerminarCarga()
    {
        estaCargado = false;
        Disparar();
    }
}
