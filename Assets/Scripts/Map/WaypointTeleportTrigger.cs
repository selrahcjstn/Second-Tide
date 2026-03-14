using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class WaypointPortalCinemachine3RobustFade : MonoBehaviour
{
    [Header("Teleport")]
    public Transform destination;
    public Vector2 spawnOffset = new Vector2(0f, 1f);

    [Header("Camera")]
    public CinemachineCamera cineCamera;
    public CinemachineConfiner2D confiner;
    public Collider2D newBoundingShape2D;

    [Header("Fade")]
    public float fadeOutTime = 0.2f;
    public float fadeInTime = 0.2f;

    [Header("Filter")]
    public string playerTag = "Player";

    [Header("Safety")]
    public float globalCooldownSeconds = 0.35f;

    private static bool teleportInProgress = false;
    private static float nextGlobalAllowedTime = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (destination == null) return;

        if (teleportInProgress) return;
        if (Time.unscaledTime < nextGlobalAllowedTime) return;

        StartCoroutine(TeleportRoutine(other));
    }

    private IEnumerator TeleportRoutine(Collider2D playerCol)
    {
        teleportInProgress = true;
        nextGlobalAllowedTime = Time.unscaledTime + globalCooldownSeconds;

        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut(fadeOutTime);

        Vector3 target = destination.position + (Vector3)spawnOffset;

        bool colliderWasEnabled = playerCol.enabled;
        playerCol.enabled = false;

        // Teleport player
        Rigidbody2D rb = playerCol.attachedRigidbody;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = new Vector2(target.x, target.y);
        }
        else
        {
            playerCol.transform.position = target;
        }

        if (confiner != null && newBoundingShape2D != null)
        {
            confiner.BoundingShape2D = newBoundingShape2D;
            confiner.InvalidateBoundingShapeCache();
        }

        yield return null;
        yield return null;

        if (confiner != null)
            confiner.InvalidateBoundingShapeCache();

        if (cineCamera != null)
        {
            cineCamera.PreviousStateIsValid = false;
            Vector3 camPos = cineCamera.transform.position;
            cineCamera.transform.position = new Vector3(target.x, target.y, camPos.z);

            yield return null;
            cineCamera.PreviousStateIsValid = false;
            camPos = cineCamera.transform.position;
            cineCamera.transform.position = new Vector3(target.x, target.y, camPos.z);
        }

        playerCol.enabled = colliderWasEnabled;

        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeIn(fadeInTime);

        teleportInProgress = false;
    }
}