using UnityEngine;

public class DisparoAleatorio : MonoBehaviour
{
    public GameObject bala;
    public Transform puntoDisparo;
    private Color[] colores = { Color.red, Color.green, Color.blue, Color.yellow, Color.white };
    private void OnMouseDown()
    {
        GameObject instancia = Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);
        float tamaño = Random.Range(0.5f, 1.5f);
        instancia.transform.localScale = new Vector3(tamaño, tamaño, tamaño);
        float fuerza = Random.Range(10f, 30f);

        Rigidbody rb = instancia.GetComponent<Rigidbody>();
        rb.AddForce(puntoDisparo.forward * fuerza, ForceMode.VelocityChange);

        int indice = Random.Range(0, colores.Length);
        instancia.GetComponent<Renderer>().material.color = colores[indice];   
    }
}
