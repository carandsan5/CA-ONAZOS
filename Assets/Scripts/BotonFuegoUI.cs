using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class BotonFuegoUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public GameManager gameManager;
    public void OnPointerDown(PointerEventData eventData)
    {
        gameManager.EmpezarCarga();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        gameManager.TerminarCarga();
    }
}
