using UnityEngine;

public class TarimEkimMerkezi : MonoBehaviour
{
    [Header("Gerekli Nesneler")]
    [Tooltip("Sahneye ekilecek buğday Prefab'ını buraya sürükleyin.")]
    public GameObject buğdayPrefab;

    [Header("Ekim Yoğunluğu")]
    [Tooltip("Ova içine toplam kaç adet buğday ekilsin?")]
    public int toplamBugdaySayisi = 3000;

    [Header("Yükseklik Ayarları")]
    [Tooltip("Buğdayların dağlara tırmanmaması için maksimum yükseklik sınırı.")]
    public float maxEkimYuksekligi = 6.0f;

    void Start()
    {
        // Güvenlik Kontrolleri: Prefab veya Arazi yoksa kodu çalıştırma
        if (buğdayPrefab == null || Terrain.activeTerrain == null)
        {
            Debug.LogError("TarimEkimMerkezi: Buğday Prefab'ı veya Aktif Terrain bulunamadı!");
            return;
        }

        Terrain terrain = Terrain.activeTerrain;
        TerrainData terrainData = terrain.terrainData;
        
        // Arazinin dünyadaki gerçek başlangıç pozisyonunu ve boyutlarını alıyoruz
        Vector3 terrainPos = terrain.transform.position;
        Vector3 terrainSize = terrainData.size;

        int ekilenAdet = 0;
        int denemeSayisi = 0;
        
        // Sonsuz döngüye girmemek için maksimum deneme sınırı koyuyoruz
        while (ekilenAdet < toplamBugdaySayisi && denemeSayisi < toplamBugdaySayisi * 10)
        {
            denemeSayisi++;

            // 🚨 GÜVENLİ ALAN: Dışarıdaki gri çerçeveye taşmamak için kenarlardan %20 kırpıyoruz.
            // Sadece ortadaki %60'lık verimli ova alanında rastgele oranlar seçilir.
            float rastgeleXOrani = Random.Range(0.2f, 0.8f);
            float rastgeleZOrani = Random.Range(0.2f, 0.8f);

            // Seçilen oranları arazinin gerçek dünya koordinatlarına dönüştürüyoruz
            float dunyaX = terrainPos.x + (rastgeleXOrani * terrainSize.x);
            float dunyaZ = terrainPos.z + (rastgeleZOrani * terrainSize.z);

            Vector3 ekimPozisyonu = new Vector3(dunyaX, 0f, dunyaZ);
            
            // Unity, arazinin o koordinattaki tam yüksekliğini otomatik ölçer
            float araziYuksekligi = terrain.SampleHeight(ekimPozisyonu);

            // 🚨 KRİTİK DÜZELTME: '>= 0f' yaparak yüksekliği tam sıfır olan ortadaki düz ovayı yakalıyoruz.
            // Aynı zamanda 'maxEkimYuksekligi' ile dağlık alanları eliyoruz.
            if (araziYuksekligi >= 0f && araziYuksekligi < maxEkimYuksekligi)
            {
                // Yüksekliği arazinin gerçek taban yüksekliğiyle eşitliyoruz (Havada asılı kalmazlar)
                ekimPozisyonu.y = araziYuksekligi + terrainPos.y;

                // Doğal dursunlar diye Y ekseninde 0 ile 360 derece arası rastgele döndürüyoruz
                Quaternion rastgeleRotasyon = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                
                // Buğdayı dünyaya yerleştiriyoruz
                GameObject yeniBugday = Instantiate(buğdayPrefab, ekimPozisyonu, rastgeleRotasyon);
                
                // Hiyerarşi panelinde binlerce nesne kirlilik yaratmasın diye 
                // üretilen her buğdayı Yeni_Ekim_Merkezi'nin altına (Child) topluyoruz.
                yeniBugday.transform.SetParent(transform, true);
                
                ekilenAdet++;
            }
        }

        Debug.Log($"Ekim İşlemi Başarıyla Tamamlandı! Toplam Ekilen Buğday: {ekilenAdet}");
    }
}