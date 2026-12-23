using UnityEngine;

public class CambiarMaterial : MonoBehaviour
{
    public Renderer rendererColor;
    public Material materialNuevo;
    private Material materialOriginal;

    private void Start()
    {
        materialOriginal = rendererColor.material;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bala"))
        {
            rendererColor.material = materialNuevo;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Bala"))
        {
            rendererColor.material = materialOriginal;
        }   
    }
}
