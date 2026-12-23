using UnityEngine;

public class DestruirDiana : MonoBehaviour
{
    private int impactos = 0;
    private bool rotar = false;
    private GameManager gameManager;


    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bala"))
        {
            impactos++;
            Destroy(collision.gameObject);
            if (impactos == 1)
            {
                gameManager.GenerarDiana();
                Destroy(gameObject);
                gameManager.ContarDiana();
            }
        }
        
    }

}
