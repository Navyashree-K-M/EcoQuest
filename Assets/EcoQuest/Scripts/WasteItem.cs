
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

    public void Collect()
    {
        Debug.Log(wasteName + " collected!");
        Destroy(gameObject);
    }
}


