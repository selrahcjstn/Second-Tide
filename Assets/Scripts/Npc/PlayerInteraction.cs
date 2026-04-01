using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private NPC nearby;

    private void Update()
    {
        nearby = null;
        var npcs = Object.FindObjectsByType<NPC>(FindObjectsSortMode.None);
        foreach (var npc in npcs)
        {
            if (npc != null && npc.IsPlayerNearby())
            {
                nearby = npc;
                break;
            }
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (DialogManager.Instance != null && DialogManager.Instance.IsDialogActive()) return;
            if (nearby != null) nearby.Interact();
        }
    }
}