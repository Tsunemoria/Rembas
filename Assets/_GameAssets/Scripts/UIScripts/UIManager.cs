using UnityEngine;
using UnityEngine.UI; // EKSİK OLAN KÜTÜPHANE BURADA (Image kullanabilmek için şart)
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Game Over Arayüzü")]
    public GameObject gameOverPanel; 
    public float showDelay = 1.5f;

    [Header("Silah Arayüzü")]
    public Image weapon1_UI; // 1. Silahın çerçevesi/resmi
    public Image weapon2_UI; // 2. Silahın çerçevesi/resmi

    private void OnEnable()
    {
        Health.OnPlayerDeath += StartGameOverSequence;
        PlayerShooting.OnWeaponChanged += UpdateWeaponUI; // Fişeği dinle
    }

    private void OnDisable()
    {
        Health.OnPlayerDeath -= StartGameOverSequence;
        PlayerShooting.OnWeaponChanged -= UpdateWeaponUI; // Dinlemeyi bırak
    }

    // EKSİK OLAN ASIL FONKSİYON BURASI! Fişek patladığında burası çalışacak:
    private void UpdateWeaponUI(int weaponIndex)
    {
        if (weaponIndex == 0) // 1. Silah Seçildiyse
        {
            weapon1_UI.color = new Color(1f, 1f, 1f, 1f);   // 1. Silahı %100 Parlak yap
            weapon2_UI.color = new Color(1f, 1f, 1f, 0.4f); // 2. Silahı %40 Sönük yap
        }
        else if (weaponIndex == 1) // 2. Silah Seçildiyse
        {
            weapon1_UI.color = new Color(1f, 1f, 1f, 0.4f); // 1. Silahı %40 Sönük yap
            weapon2_UI.color = new Color(1f, 1f, 1f, 1f);   // 2. Silahı %100 Parlak yap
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
