using UnityEngine;
using UnityEngine.EventSystems;

public class EcoLitter : MonoBehaviour, IPointerClickHandler
{
    public Transform player;
    public EcoWorldScoreManager scoreManager;
    public float useDistance = 1.5f;

    public void OnPointerClick(PointerEventData eventData)
    {
        Vector3 gap = transform.position - player.position;
        gap.y = 0;
        if (gap.magnitude > useDistance) return;   // too far away

        scoreManager.AddPoints(5);
        gameObject.SetActive(false);
    }
}