using UnityEngine;
using System.Collections.Generic;

public class TextManager : MonoBehaviour
{
    public static TextManager instance;

    [Header("Havuz Ayarları")]
    public GameObject damageTextPrefab; // Hazırladığın Prefab buraya sürüklenecek
    public int poolSize = 30; // Oyun başında kaç tane hazırda beklesin?

    private List<GameObject> textPool = new List<GameObject>();

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Oyun başlarken havuzu görünmez yazılarla doldur
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(damageTextPrefab, transform);
            obj.SetActive(false);
            textPool.Add(obj);
        }
    }

    // Düşmanlar hasar yediğinde bu fonksiyonu çağıracak
    public void ShowDamageText(int amount, Vector3 position)
    {
        GameObject textObj = GetTextFromPool();
        if (textObj != null)
        {
            textObj.transform.position = position;
            textObj.SetActive(true);
            textObj.GetComponent<DamageText>().Setup(amount);
        }
    }

    // Havuzdan boşta olan (kapalı) bir yazı bulur
    private GameObject GetTextFromPool()
    {
        foreach (GameObject obj in textPool)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }
        
        // GÜVENLİK KİLİDİ: Eğer 30 yazı aynı anda yetmezse (çok pompalı sıktıysan), 
        // oyun çökmesin diye yeni bir tane üretip havuza ekler.
        GameObject newObj = Instantiate(damageTextPrefab, transform);
        newObj.SetActive(false);
        textPool.Add(newObj);
        return newObj;
    }
}
