using UnityEngine;

public class BuğdayBuyume : MonoBehaviour
{
    public float buyumeHizi = 0.3f;
    public float maxHeight = 1f;   // Artık bu değer bir 'çarpan' (1 = tam boyu)
    public float minHeight = 0.1f; // Başlangıçta orijinal boyunun %10'u kadar olsun

    private Vector3 orijinalScale;
    private float mevcutBuyumeOrani;

    void Start()
    {
        // Modelin editördeki gerçek, bozulmamış boyutunu hafızaya alıyoruz
        orijinalScale = transform.localScale;
        
        mevcutBuyumeOrani = minHeight;
        // Orijinal boyutları koruyarak sadece oranla çarpıyoruz
        transform.localScale = orijinalScale * mevcutBuyumeOrani;
    }

    void Update()
    {
        if (mevcutBuyumeOrani < maxHeight)
        {
            mevcutBuyumeOrani += buyumeHizi * Time.deltaTime;
            
            // Her karede orijinal boyutları bozmadan pürüzsüzce büyütüyoruz
            transform.localScale = orijinalScale * mevcutBuyumeOrani;
        }
    }

    // Dışarıdan müdahale etmek istersen (Örn: Gübre basınca direkt büyütmek için)
    public void SetHeight(float oran)
    {
        mevcutBuyumeOrani = Mathf.Clamp(oran, minHeight, maxHeight);
        transform.localScale = orijinalScale * mevcutBuyumeOrani;
    }
}