using UnityEngine;
using UnityEngine.EventSystems;

public class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public Vector2 Value { get; private set; }

    public void OnPointerDown(PointerEventData data) => OnDrag(data);

    public void OnDrag(PointerEventData data)
    {
        RectTransform area = (RectTransform)transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, data.position, data.pressEventCamera, out Vector2 point);
        float radius = area.rect.width / 2f;
        Value = Vector2.ClampMagnitude(point / radius, 1f);
        handle.anchoredPosition = Value * radius;
    }

    public void OnPointerUp(PointerEventData data)
    {
        Value = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}