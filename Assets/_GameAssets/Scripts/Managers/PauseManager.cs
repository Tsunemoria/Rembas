using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Arayüz Bağlantıları")]
    public GameObject pausePanel;
    public GameObject fpsCounterUI;
    public GameObject crosshairUI;

    [Header("Ses Bağlantıları")]
    public AudioMixer gameMixer;

    private bool isPaused = false;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined; 

        if(crosshairUI != null) crosshairUI.SetActive(true);
        if(pausePanel != null) pausePanel.SetActive(false);
    }

    // --- YENİ EKLENEN KISIM ---
    // Update fonksiyonu silindi. Player Input bileşeni bu fonksiyonu tetikleyecek.
    public void OnPauseInput()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }
    // --------------------------

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        
        if(crosshairUI != null) crosshairUI.SetActive(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        
        if(crosshairUI != null) crosshairUI.SetActive(true);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitToMap()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void ToggleFPS(bool isOn)
    {
        if (fpsCounterUI != null)
        {
            fpsCounterUI.SetActive(isOn);
        }
    }

    public void ToggleMusic(bool isOn)
    {
        float volume = isOn ? 0f : -80f;
        gameMixer.SetFloat("MusicVol", volume);
    }

    public void ToggleSFX(bool isOn)
    {
        float volume = isOn ? 0f : -80f;
        gameMixer.SetFloat("SFXVol", volume);
    }
}