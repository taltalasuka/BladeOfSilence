using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonsHold : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    private Movement _playerMovement;

    private void Start()
    {
        _playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _playerMovement.isRunning = true;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        _playerMovement.isRunning = false;
    }
}
