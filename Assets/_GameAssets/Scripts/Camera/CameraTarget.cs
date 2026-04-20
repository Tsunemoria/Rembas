using UnityEngine;

public class CameraTarget : MonoBehaviour
{
    [Header("Referanslar")]
    public Transform player;

    [Header("Kamera Ayarları")]
    [Tooltip("Kamera fareden oyuncuya en fazla ne kadar uzaklaşabilir? (Sınır)")]
    public float maxDistance = 3f;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        // Eğer oyuncu öldüyse/yoksa kamerayı oynatma
        if (player == null) return;

        // 1. Farenin dünyadaki konumunu al
        Vector3 mousePos = mainCam.ScreenToWorldPoint(InputHandler.Instance.MousePosition);
        mousePos.z = 0f;

        // 2. Oyuncu ile farenin tam orta noktasını hesapla
        Vector3 targetPos = (player.position + mousePos) / 2f;

        // 3. Kameranın karakterden ÇOK FAZLA uzaklaşıp ekranı kaybetmesini engelle
        Vector3 direction = targetPos - player.position;
        if (direction.magnitude > maxDistance)
        {
            targetPos = player.position + (direction.normalized * maxDistance);
        }

        // Bu görünmez objeyi hesaplanan o mükemmel noktaya taşı
        transform.position = targetPos;
    }
}
