using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Pauses the game and shows the sound settings and controls. Also used as the main menu's settings screen.
/// The buttons call these methods from their events in the Inspector.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public GameObject panel; // The menu itself, hidden until opened
    public Selectable firstSelected; // Highlighted when the menu opens, for gamepads
    public Slider volumeSlider;
    public Toggle soundToggle; // On means sound is on

    private GameObject previouslySelected; // What was highlighted before the menu opened
    private bool isOpen = false;

    private void Start()
    {
        volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        soundToggle.SetIsOnWithoutNotify(!GameSettings.Muted);
    }

    private void Update()
    {
        if (GameInput.PausePressed)
        {
            if (isOpen) Close(); else Open();
        }
        else if (isOpen && GameInput.BackPressed)
        {
            Close();
        }
    }

    private void OnDestroy()
    {
        if (isOpen) SetPaused(false); // Time and audio are shared by every scene, so never leave them paused
    }

    public void Open()
    {
        SetPaused(true);
        previouslySelected = EventSystem.current.currentSelectedGameObject;
        EventSystem.current.SetSelectedGameObject(firstSelected.gameObject);
    }

    public void Close()
    {
        SetPaused(false);
        GameSettings.Save();
        EventSystem.current.SetSelectedGameObject(previouslySelected);
    }

    public void Restart()
    {
        GameSettings.Save();
        GameFlow.StartNewRun();
    }

    public void ReturnToMainMenu()
    {
        GameSettings.Save();
        GameFlow.ReturnToMainMenu();
    }

    public void SetVolume(float volume)
    {
        GameSettings.Volume = volume;
    }

    public void SetSoundOn(bool isOn)
    {
        GameSettings.Muted = !isOn;
    }

    private void SetPaused(bool paused)
    {
        isOpen = paused;
        panel.SetActive(paused);
        if (paused) GamePause.Hold(this); else GamePause.Release(this);
        AudioListener.pause = paused; // The music ignores this, so the volume slider can be heard
    }
}
