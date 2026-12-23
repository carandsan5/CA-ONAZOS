using UnityEngine;

public class FuerzaBala : MonoBehaviour
{
    public GameObject Bala;
    public Transform puntoDisparo;
    private GameObject instancia;
    public float velocidadDisparo = 10f;

    private void OnMouseDown()
    {
        Disparar();
    }

    private void Update()
    {
        if (instancia != null)
        {
            float distance = Vector3.Distance(instancia.transform.position, puntoDisparo.position);
            if (distance < 3f) 
            {
                Random.ColorHSV();
            }
        }
    }

    void Disparar()
    {
        instancia = Instantiate(Bala, puntoDisparo.position, puntoDisparo.rotation);
        if (instancia.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(puntoDisparo.forward *  velocidadDisparo, ForceMode.VelocityChange);
        }
    }
}
