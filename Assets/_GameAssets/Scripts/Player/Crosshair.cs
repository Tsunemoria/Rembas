using UnityEngine;
using UnityEngine.InputSystem;

public class Crosshair : MonoBehaviour
{
    void Start()
    {
        // Oyun başladığında standart Windows fare okunu gizle
        Cursor.visible = false;
        
        // YENİ: Oyuncunun ölüm haberine abone ol
        Health.OnPlayerDeath += ShowNormalMouse;
    }

    private void OnDestroy()
    {
        // YENİ: Obje silinirse abonelikten çık (Hata almamak için güvenlik kilidi)
        Health.OnPlayerDeath -= ShowNormalMouse;
    }

    void Update()
    {
        // Farenin ekrandaki pozisyonunu Yeni Input System ile alıyoruz
        if (Mouse.current != null)
        {
            transform.position = Mouse.current.position.ReadValue();
        }
    }

    // YENİ: Oyuncu öldüğünde çalışacak fonksiyon
    private void ShowNormalMouse()
    {
        Cursor.visible = true; // Gerçek fareyi geri getir
        gameObject.SetActive(false); // Nişangah resmini ekrandan kaldır
    }
}
