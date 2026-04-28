using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro; 
using System; // Action kullanmak için gerekli

public class UIManager : MonoBehaviour
{
    [Header("Game Over Arayüzü")]
    public GameObject gameOverPanel; 
    public float showDelay = 1.5f;

    [Header("Win Arayüzü")] // YENİ EKLENDİ
    public GameObject winPanel; 

    [Header("Silah Arayüzü")]
    public Image weapon1_UI; 
    public Image weapon2_UI; 

    [Header("Dalga Bilgileri Arayüzü")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemyCountText;
    public TextMeshProUGUI timerText;

    private void OnEnable()
    {
        Health.OnPlayerDeath += StartGameOverSequence;
        PlayerShooting.OnWeaponChanged += UpdateWeaponUI; 
        
        SpawnManager.OnWaveChanged += UpdateWaveText;
        SpawnManager.OnEnemyCountChanged += UpdateEnemyCountText;
        SpawnManager.OnTimerChanged += UpdateTimerText;
        
        // YENİ EKLENDİ: Oyun kazanıldığında tetiklenecek
        SpawnManager.OnGameWon += ShowWinScreen; 
    }

    private void OnDisable()
    {
        Health.OnPlayerDeath -= StartGameOverSequence;
        PlayerShooting.OnWeaponChanged -= UpdateWeaponUI; 

        SpawnManager.OnWaveChanged -= UpdateWaveText;
        SpawnManager.OnEnemyCountChanged -= UpdateEnemyCountText;
        SpawnManager.OnTimerChanged -= UpdateTimerText;
        
        SpawnManager.OnGameWon -= ShowWinScreen;
    }

    // YENİ EKLENDİ: Kazanma Ekranını Göster
    private void ShowWinScreen()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f; // Oyunu dondur
            Cursor.visible = true; // Fare imlecini görünür yap
        }
    }

    // YENİ EKLENDİ: Ana Menüye Dönüş
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Zamanı düzelt
        // Eğer Ana Menü sahnene 0 indexini verdiysen 0 kalabilir, 
        // Veya sahne adını string olarak yazabilirsin: SceneManager.LoadScene("MainMenu");
        SceneManager.LoadScene(0); 
    }

    private void UpdateWaveText(int wave) { if (waveText != null) waveText.text = "Wave : " + wave; }
    private void UpdateEnemyCountText(int count) { if (enemyCountText != null) enemyCountText.text = " " + count; }
    private void UpdateTimerText(float time) { if (timerText != null) timerText.text = " " + Mathf.CeilToInt(time).ToString(); }

    private void UpdateWeaponUI(int weaponIndex)
    {
        if (weaponIndex == 0) 
        {
            weapon1_UI.color = new Color(1f, 1f, 1f, 1f);   
            weapon2_UI.color = new Color(1f, 1f, 1f, 0.4f); 
        }
        else if (weaponIndex == 1) 
        {
            weapon1_UI.color = new Color(1f, 1f, 1f, 0.4f); 
            weapon2_UI.color = new Color(1f, 1f, 1f, 1f);   
        }
    }

    private void StartGameOverSequence() { StartCoroutine(ShowPanelWithDelay()); }

    private IEnumerator ShowPanelWithDelay()
    {
        yield return new WaitForSeconds(showDelay); 
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
            Time.timeScale = 0f; // Öldüğünde de oyunu dondurmak mantıklı olabilir
            Cursor.visible = true;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Dondurulmuş zamanı çöz
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
