using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // YENİ EKLENDİ: Zamanlayıcı (Coroutine) kullanabilmek için şart!

public class UIManager : MonoBehaviour
{
    [Header("Arayüz Elemanları")]
    public GameObject gameOverPanel; 

    [Header("Ayarlar")]
    [Tooltip("Öldükten kaç saniye sonra Game Over ekranı gelsin?")]
    public float showDelay = 1.5f; // YENİ EKLENDİ: Gecikme süresi

    // Sinyal fişeğini dinlemeye başla
    private void OnEnable()
    {
        Health.OnPlayerDeath += StartGameOverSequence; // Fonksiyonun adını değiştirdik
    }

    // Obje kapanırsa dinlemeyi bırak
    private void OnDisable()
    {
        Health.OnPlayerDeath -= StartGameOverSequence;
    }

    // Fişek atıldığında (Oyuncu öldüğünde) artık direkt açmıyoruz, sayacı başlatıyoruz
    private void StartGameOverSequence()
    {
        StartCoroutine(ShowPanelWithDelay());
    }

    // YENİ EKLENDİ: Geri sayım yapan zamanlayıcı
    private IEnumerator ShowPanelWithDelay()
    {
        // Belirlediğimiz süre (showDelay) kadar hiçbir şey yapmadan bekle
        yield return new WaitForSeconds(showDelay); 

        // Süre dolunca paneli aç
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
        }
    }

    // Butona tıkladığımızda çalışacak fonksiyon
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
