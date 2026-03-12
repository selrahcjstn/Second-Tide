using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public enum IconType { None, Check, Cross, Alert }

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance;

    [Header("Settings")]
    public GameObject notificationPrefab;
    public float displayTime = 3f;
    public float fadeTime = 0.5f;

    [Header("Default Icons")]
    public Sprite checkIcon;
    public Sprite crossIcon;
    public Sprite alertIcon;

    void Awake()
    {
        Instance = this;
    }

    public void ShowNotification(string message, IconType type = IconType.None)
    {
        GameObject newNotification = Instantiate(notificationPrefab, transform, false);
        newNotification.transform.SetAsLastSibling();

        TextMeshProUGUI text = newNotification.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null) text.text = message;

        Sprite chosenIcon = null;
        switch (type)
        {
            case IconType.Check: chosenIcon = checkIcon; break;
            case IconType.Cross: chosenIcon = crossIcon; break;
            case IconType.Alert: chosenIcon = alertIcon; break;
        }

        if (chosenIcon != null)
        {
            Transform iconParent = newNotification.transform.Find("Icon");
            if (iconParent != null)
            {
                Transform iconHandler = iconParent.Find("NotifIconHandler");
                if (iconHandler != null)
                {
                    Image iconImage = iconHandler.GetComponent<Image>();
                    if (iconImage != null) iconImage.sprite = chosenIcon;
                }
            }
        }

        Canvas.ForceUpdateCanvases();

        CanvasGroup group = newNotification.GetComponent<CanvasGroup>();
        if (group == null) group = newNotification.AddComponent<CanvasGroup>();
        group.alpha = 1f;

        StartCoroutine(FadeAndDestroy(newNotification));
    }

    IEnumerator FadeAndDestroy(GameObject notification)
    {
        CanvasGroup group = notification.GetComponent<CanvasGroup>();

        yield return new WaitForSeconds(displayTime);

        float elapsed = 0;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            if (group != null) group.alpha = Mathf.Lerp(1, 0, elapsed / fadeTime);
            yield return null;
        }

        Destroy(notification);
    }
}