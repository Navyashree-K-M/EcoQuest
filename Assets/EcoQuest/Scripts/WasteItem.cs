using TMPro;
using UnityEngine;

public enum WasteCategory
{
    Wet,
    Dry,
    Hazardous,
    Special
}

public class WasteItem : MonoBehaviour
{
    [Header("Waste Information")]
    public string wasteName;
    public WasteCategory category;
    public int ecoPoints = 10;

    private TextMeshPro label;

    private void Start()
    {
        // Create a name tag for this item
        label = new GameObject(wasteName + " Label").AddComponent<TextMeshPro>();
        label.text = wasteName;
        label.fontSize = 0.2f;
        label.alignment = TextAlignmentOptions.Center;
        label.rectTransform.sizeDelta = new Vector2(0.3f, 0.05f);
    }

    private void LateUpdate()
    {
        // Keep the tag above the item and facing the phone
        Bounds bounds = GetComponentInChildren<Renderer>().bounds;
        label.transform.position =
            bounds.center + Vector3.up * (bounds.extents.y + 0.04f);
        label.transform.rotation = Camera.main.transform.rotation;
    }

    private void OnDestroy()
    {
        // Remove the tag when the item is collected
        if (label != null) Destroy(label.gameObject);
    }

    public void Collect()
    {
        Debug.Log(wasteName + " collected!");
        Destroy(gameObject);
    }
}