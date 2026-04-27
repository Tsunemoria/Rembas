using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Coroutine kullanabilmek için eklendi

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public GameObject canvasObject; // Gizleyip göstereceğimiz ana Canvas
    public float showDuration = 3f; // Hasar yedikten sonra bar kaç saniye ekranda kalsın?

    private Coroutine hideCoroutine;

    // Oyunu başlattığımızda barı sakla
    void Start()
    {
        if (canvasObject != null)
        {
            canvasObject.SetActive(false);
        }
    }

    public void SetMaxHealth(float health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetHealth(float health)
    {
        slider.value = health;
        
        // Canımız ful değilse barı göster
        if (health < slider.maxValue)
        {
            ShowBar();
        }
    }

    private void ShowBar()
    {
        if (canvasObject != null)
        {
            canvasObject.SetActive(true); // Barı görünür yap

            // Eğer önceden başlamış bir gizleme sayacı varsa onu iptal et (Süreyi sıfırla)
            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
            }

            // Yeni bir gizleme sayacı başlat
            hideCoroutine = StartCoroutine(HideBarAfterDelay());
        }
    }

    // Bekleyip barı tekrar gizleyen fonksiyon
    private IEnumerator HideBarAfterDelay()
    {
        yield return new WaitForSeconds(showDuration);
        
        if (canvasObject != null)
        {
            canvasObject.SetActive(false);
        }
    }
}