using UnityEngine;
using UnityEngine.EventSystems;

// Put this on every object the student can tap (tap, lamp, bottle...).
// The object also needs a Collider, and the camera needs a Physics Raycaster.
public class EcoObject : MonoBehaviour, IPointerClickHandler
{
    [Header("Text shown to the student")]
    public string objectName = "Water Tap";
    [TextArea] public string problem = "A running tap wastes clean water.";
    public string correctAction = "Turn off the tap";
    public string wrongAction = "Leave it running";
    [TextArea] public string benefit = "Turning it off saves water for people and nature.";

    [Header("Scene links")]
    public GameObject wasteEffect;          // water stream, lamp light, etc.
    public EcoWorldEducationUI educationUI;
    public EcoWorldScoreManager scoreManager;
    public int points = 10;
    public Transform player;
    public float useDistance = 1.5f;
    private bool completed;
    public bool IsCompleted => completed;

    // Unity calls this when the object is clicked or touched.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (completed) return;

        if (player != null)
        {
            // Measure along the floor, ignoring height
            Vector3 gap = transform.position - player.position;
            gap.y = 0;

            if (gap.magnitude > useDistance)
            {
                educationUI.ShowMessage(objectName, "Walk closer to use this.");
                return;
            }
        }

        educationUI.Show(this);
    }

    // Called when the student picks the correct action.
    public void Complete()
    {
        if (completed) return;   // never give points twice
        completed = true;

        if (wasteEffect != null) wasteEffect.SetActive(false);
        scoreManager.AddPoints(points);
    }
}
