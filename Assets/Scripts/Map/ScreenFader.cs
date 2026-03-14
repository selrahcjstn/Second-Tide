using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    public Image fadeImage;

    public float defaultFadeOutTime = 0.2f;
    public float defaultFadeInTime = 0.2f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (fadeImage != null)
        {
            var c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
    }

    public IEnumerator FadeOut(float duration = -1f)
    {
        if (duration < 0f) duration = defaultFadeOutTime;
        yield return FadeTo(1f, duration);
    }

    public IEnumerator FadeIn(float duration = -1f)
    {
        if (duration < 0f) duration = defaultFadeInTime;
        yield return FadeTo(0f, duration);
    }

    IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (fadeImage == null) yield break;

        var c = fadeImage.color;
        float startAlpha = c.a;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
            fadeImage.color = c;
            yield return null;
        }

        c.a = targetAlpha;
        fadeImage.color = c;
    }
}