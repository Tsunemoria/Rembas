using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro; // YENİ EKLENDİ: Yazılar (Text) için gerekli kütüphane

public class UIManager : MonoBehaviour
{
    [Header("Game Over Arayüzü")]
    public GameObject gameOverPanel; 
    public float showDelay = 1.5f;

    [Header("Silah Arayüzü")]
    public Image weapon1_UI; 
    public Image weapon2_UI; 

    [Header("Dalga Bilgileri Arayüzü")] // YENİ EKLENDİ
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemyCountText;
    public TextMeshProUGUI timerText;

    private void OnEnable()
    {
        Health.OnPlayerDeath += StartGameOverSequence;
        PlayerShooting.OnWeaponChanged += UpdateWeaponUI; 
        
        // YENİ EKLENDİ: SpawnManager'dan gelen fişekleri dinle
        SpawnManager.OnWaveChanged += UpdateWaveText;
        SpawnManager.OnEnemyCountChanged += UpdateEnemyCountText;
        SpawnManager.OnTimerChanged += UpdateTimerText;
    }

    private void OnDisable()
    {
        Health.OnPlayerDeath -= StartGameOverSequence;
        PlayerShooting.OnWeaponChanged -= UpdateWeaponUI; 

        // YENİ EKLENDİ: Dinlemeyi bırak
        SpawnManager.OnWaveChanged -= UpdateWaveText;
        SpawnManager.OnEnemyCountChanged -= UpdateEnemyCountText;
        SpawnManager.OnTimerChanged -= UpdateTimerText;
    }

    // YENİ EKLENDİ: Fişekler patladığında ekrandaki yazıları değiştiren fonksiyonlar
    private void UpdateWaveText(int wave)
    {
        if (waveText != null) waveText.text = "Wave : " + wave;
    }

    private void UpdateEnemyCountText(int count)
    {
        if (enemyCountText != null) enemyCountText.text = " " + count;
    }

    private void UpdateTimerText(float time)
    {
        if (timerText != null) timerText.text = " " + Mathf.CeilToInt(time).ToString();
    }

    // --- (Aşağıdaki kısımlar senin eski kodların, hiç dokunmadık) ---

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

    private void StartGameOverSequence()
    {
        StartCoroutine(ShowPanelWithDelay());
    }

    private IEnumerator ShowPanelWithDelay()
    {
        yield return new WaitForSeconds(showDelay); 
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
