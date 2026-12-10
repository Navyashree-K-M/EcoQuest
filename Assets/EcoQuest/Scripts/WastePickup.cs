using UnityEngine;

public class WastePickup : MonoBehaviour
{
    public MissionManager missionManager;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            missionManager.CollectWaste();
            gameObject.SetActive(false);
        }
    }
}