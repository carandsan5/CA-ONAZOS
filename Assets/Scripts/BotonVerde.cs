using UnityEngine;

public class BotonVerde : MonoBehaviour
{
    public GameManager gameManager;

    private void OnMouseDown()
    {
        gameManager.EmpezarCarga();
    }

    private void OnMouseUp()
    {
        gameManager.TerminarCarga();
    }
}
