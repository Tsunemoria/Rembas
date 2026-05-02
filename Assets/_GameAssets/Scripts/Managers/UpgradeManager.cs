using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro kullanıyorsan

public class UpgradeManager : MonoBehaviour
{
    public GameObject upgradePanel;
    public PlayerMovement playerMovement;
    public Health playerHealth;
    public PlayerShooting playerShooting;

    // Oyunu durdurup ekranı açan fonksiyon
    public void OpenUpgradeMenu()
    {
        upgradePanel.SetActive(true);
        Time.timeScale = 0f; // Oyunu dondur!
        Cursor.visible = true; // Mouse'u göster
    }

    // SEÇENEK 1: Hareket Hızı
    public void UpgradeSpeed()
    {
        playerMovement.moveSpeed += 1.5f; // Hızı artır
        CloseMenu();
    }

    // SEÇENEK 2: Can Artışı
    public void UpgradeMaxHealth()
    {
        playerHealth.maxHealth += 20; // Max kapasiteyi artır
        playerHealth.Heal(20); // Artan miktar kadar can ver
        CloseMenu();
    }

    // SEÇENEK 3: Hasar Artışı
    public void UpgradeDamage()
    {
        // PlayerShooting'e bir 'damageMultiplier' eklememiz gerekecek
        playerShooting.damageMultiplier += 0.25f; // %25 hasar artışı
        CloseMenu();
    }

    private void CloseMenu()
    {
        upgradePanel.SetActive(false);
        Time.timeScale = 1f; // Oyunu devam ettir
        Cursor.visible = false;
    }
}
