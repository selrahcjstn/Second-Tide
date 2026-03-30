using UnityEngine;

public enum FeedType
{
    Basic,
    Standard,
    Gold
}

public class FeedItem : MonoBehaviour
{
    [Header("Feed Settings")]
    public FeedType feedType = FeedType.Basic;

    [Tooltip("How many fish this feed can feed. (Gold can be treated as 'all' by pond logic.)")]
    [Min(1)]
    public int feedCount = 10;
}