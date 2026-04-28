using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arası geçiş için şart

public class MainMenuManager : MonoBehaviour
{
    // OYNA butonuna basıldığında çalışacak
    public void PlayGame()
    {
        // 1 numaralı sahneyi (Yani bizim asıl oyunumuzu) yükle
        SceneManager.LoadScene(1); 
    }

    // ÇIKIŞ butonuna basıldığında çalışacak (İsteğe bağlı)
    public void QuitGame()
    {
        Debug.Log("Oyundan Çıkıldı!"); // Unity editöründe çalıştığını görmek için
        Application.Quit(); // Gerçek oyunda (bilgisayara yüklendiğinde) oyunu kapatır
    }
}
