using UnityEngine;
using TMPro;

public class PondUIController : MonoBehaviour
{
    public Pond targetPond;
    public string targetPondName = "MainPond";

    public TextMeshProUGUI pondLevelText;
    public TextMeshProUGUI totalFishText;
    public TextMeshProUGUI growingText;
    public TextMeshProUGUI starvingText;

    public TextMeshProUGUI commonText;
    public TextMeshProUGUI rareText;
    public TextMeshProUGUI epicText;
    public TextMeshProUGUI legendaryText;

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
        if (targetPond == null) return;

        int totalInPond = targetPond.fishList != null ? targetPond.fishList.Count : 0;
        int mature = targetPond.GetMatureFishCount();
        int starving = targetPond.GetStarvingFishCount();
        int growing = totalInPond - mature;

        if (pondLevelText) pondLevelText.text = $"Pond Level: {targetPond.pondLevel}";
        if (totalFishText) totalFishText.text = $"Total Fish: {mature}x";
        if (growingText) growingText.text = $"Growing: {growing}x";
        if (starvingText) starvingText.text = $"Starving: {starving}x";

        int common = 0, rare = 0, epic = 0, legendary = 0;

        if (targetPond.assetPond != null)
            targetPond.GetRarityCountsFromThisPond(out common, out rare, out epic, out legendary, matureOnly: true);

        if (commonText) commonText.text = $"Common Fish: {common}x";
        if (rareText) rareText.text = $"Rare Fish: {rare}x";
        if (epicText) epicText.text = $"Epic Fish: {epic}x";
        if (legendaryText) legendaryText.text = $"Legendary Fish: {legendary}x";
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