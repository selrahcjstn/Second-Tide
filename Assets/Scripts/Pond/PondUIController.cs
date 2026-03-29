using UnityEngine;
using TMPro;

public class PondUIController : MonoBehaviour
{
    [Header("Target selection")]
    public Pond targetPond;
    public string targetPondName = "MainPond";

    [Header("UI")]
    public TextMeshProUGUI pondLevelText;
    public TextMeshProUGUI totalFishText; 
    public TextMeshProUGUI growingText;
    public TextMeshProUGUI starvingText; 

    private void OnEnable()
    {
        ResolveTargetPond();
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (targetPond == null)
        {
            Debug.LogWarning("[PondUI] No targetPond found.");
            return;
        }

        int total = targetPond.fishList != null ? targetPond.fishList.Count : 0;
        int mature = targetPond.GetMatureFishCount();
        int starving = targetPond.GetStarvingFishCount(); 

        int growing = total - mature - starving; 

        if (pondLevelText)
            pondLevelText.text = $"Pond Level: {targetPond.pondLevel}";

        if (totalFishText)
            totalFishText.text = $"Total Fish: {mature}x";

        if (growingText)
            growingText.text = $"Growing: {growing}x";

        if (starvingText)
            starvingText.text = $"Starving: {starving}x"; 
    }

    private void ResolveTargetPond()
    {
        if (targetPond != null) return;

        Pond[] ponds = Object.FindObjectsByType<Pond>(FindObjectsSortMode.None);
        if (ponds == null || ponds.Length == 0) return;

        foreach (var p in ponds)
        {
            if (p != null && p.pondName == targetPondName)
            {
                targetPond = p;
                return;
            }
        }

        targetPond = ponds[0];
    }
}