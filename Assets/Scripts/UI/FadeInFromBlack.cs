using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Loads a scene behind a black screen, which then fades away. Creates and removes itself.
/// </summary>
public class FadeInFromBlack : MonoBehaviour
{
    private const int AboveEverything = 1000;

    private Image black;

    public static void LoadScene(string sceneName, float duration)
    {
        GameObject screen = new GameObject("FadeInFromBlack", typeof(Canvas), typeof(GraphicRaycaster));
        DontDestroyOnLoad(screen); // The old scene is about to be unloaded

        Canvas canvas = screen.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = AboveEverything;

        GameObject cover = new GameObject("Black", typeof(Image));
        cover.transform.SetParent(screen.transform, false);
        RectTransform area = cover.GetComponent<RectTransform>();
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = area.offsetMax = Vector2.zero;

        FadeInFromBlack fade = screen.AddComponent<FadeInFromBlack>();
        fade.black = cover.GetComponent<Image>();
        fade.black.color = Color.black;
        fade.StartCoroutine(fade.LoadAndFade(sceneName, duration));
    }

    private IEnumerator LoadAndFade(string sceneName, float duration)
    {
        SceneManager.LoadScene(sceneName);
        yield return null; // The new scene is ready one frame later

        for (float timer = 0f; timer < duration; timer += Step())
        {
            float alpha = 1f - Mathf.SmoothStep(0f, 1f, timer / duration);
            black.color = new Color(0f, 0f, 0f, alpha);

            // Don't let anyone press a button they can't see yet
            bool isTooDark = alpha > 0.5f;
            black.raycastTarget = isTooDark;
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = !isTooDark;
            yield return null;
        }

        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
        Destroy(gameObject);
    }

    // Loading makes the first frames slow, and counting them in full would skip part of the fade
    private static float Step()
    {
        return Mathf.Min(Time.unscaledDeltaTime, 0.05f);
    }
}
