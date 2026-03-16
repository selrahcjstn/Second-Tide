using UnityEngine;

public enum QuestTargetKind
{
    NPC,
    Chest,
    Water,
    Floor
}

public class QuestTarget : MonoBehaviour
{
    [Header("Target Identity")]
    public QuestTargetKind kind;

    public string targetId;
}