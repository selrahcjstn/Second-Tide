
using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField] private DialogAsset dialog;
    [SerializeField] private float interactionRange = 2f;

    private Transform player;
    private bool inDialog;

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    public bool IsPlayerNearby()
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= interactionRange;
    }

    public void Interact()
    {
        if (inDialog) return;
        if (dialog == null) return;
        inDialog = true;
        if (DialogManager.Instance != null) DialogManager.Instance.StartDialog(dialog, this);
    }

    public void OnDialogEnd()
    {
        inDialog = false;
    }
}