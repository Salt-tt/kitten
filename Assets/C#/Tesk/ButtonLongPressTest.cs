using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonLongPressTest : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("长按需要的时间（秒）")]
    public float needPressTime = 3f;

    private bool _isPressing;

    void Update()
    {
        if (_isPressing)
        {
            CatInteractionSystem.Instance.AddTestProgress();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isPressing = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isPressing = false;
    }
}