using UnityEngine;
using TMPro; // Ekrana yazı yazdırmak için gerekli kütüphane

public class ScoreManager : MonoBehaviour
{
    // Singleton yapısı: Diğer scriptlerin bu scripte kolayca ulaşmasını sağlar
    public static ScoreManager instance; 

    private int currentScore = 0;

    [Header("UI Ayarları")]
    public TextMeshProUGUI scoreText; // Ekranda skoru göstereceğimiz yazı objesi

    void Awake()
    {
        // Sahne başladığında instance'ı bu script olarak belirle
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        UpdateUI(); // Başlangıçta skoru 0 olarak yazdır
    }

    // Skor ekleme metodu (Düşmanlar ölünce bunu çağıracak)
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateUI();
    }

    // Ekrandaki yazıyı güncelleyen metod
    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Skor: " + currentScore;
        }
        else
        {
            Debug.Log("Ekrana yazdırılamadı ama skor eklendi. Güncel Skor: " + currentScore);
        }
    }
}
