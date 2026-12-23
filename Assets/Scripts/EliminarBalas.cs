using UnityEngine;

public class EliminarBalas : MonoBehaviour
{
    private void OnMouseDown()
    {
        GameObject[] balas = GameObject.FindGameObjectsWithTag("Bala");
        for (int i = 0; i < balas.Length; i++)
        {
            Destroy(balas[i]);
        }
    }
}
