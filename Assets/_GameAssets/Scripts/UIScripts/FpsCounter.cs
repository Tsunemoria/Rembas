using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public TextMeshProUGUI fpsText;
    private float timer;

    void Update()
    {
        // FPS hesaplama formülü: 1 saniye bölü iki kare arasında geçen süre
        float fps = 1f / Time.unscaledDeltaTime;
        
        // Saniyede 10 kere güncellesin (Sürekli titreyip göz yormaması için)
        if (Time.unscaledTime > timer)
        {
            fpsText.text = "FPS: " + Mathf.Ceil(fps).ToString();
            timer = Time.unscaledTime + 0.1f; 
        }
    }
}
