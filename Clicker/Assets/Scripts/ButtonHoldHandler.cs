using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private ClickerGame clickerGame;
    private bool isHolding = false;
    private float holdTimer = 0f;
    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
    }

    private void Update()
    {
        if (isHolding)
        {
            holdTimer += Time.deltaTime;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button.interactable)
        {
            isHolding = true;
            holdTimer = 0f;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        clickerGame.OnButtonClickEnd(holdTimer);
        holdTimer = 0;
    }

    private void OnHoldComplete()
    {
        Debug.Log("Кнопка удержана!");
     
    }
    
}