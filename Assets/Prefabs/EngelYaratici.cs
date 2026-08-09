using UnityEngine;

public class EngelYaratici : MonoBehaviour
{
    [Header("Üretim Ayarları")]
    public GameObject engelPrefab;
    public GameObject daralanTunelPrefab; 
    
    public GameObject diken1Prefab; // Zemin dikeni
    public GameObject diken2Prefab; // Tavan dikeni

    [Header("Can Sistemi")]
    public GameObject canPrefab; 
    public float canUretimSuresi = 25f; 
    public float canMinY = -1.5f; 
    public float canMaxY = 3.5f;  

    [Header("Doğma Konumu")]
    public float dogumX = 15f; 
    
    [Header("Engel Yükseklik Sınırları")]
    public float minY = -1.75f; 
    public float maxY = 3.95f;  

    [Header("Zorluk Ayarları")]
    public float tunelIhtimali = 40f; 
    public float nefesAlmaSuresi = 2f; 
    
    public static float globalZorlukCarpani = 1f; 
    
    private float toplamOyunSuresi = 0f;
    private float zamanSayaci = 0f;
    private float canZamanSayaci = 0f; 
    private float siradakiBeklemeSuresi = 0f;
    private float sonTunelZamani = -10f; 
    private float sonUretilenY = 999f; 

    void Start()
    {
        ZamanlamayiBelirle();
        globalZorlukCarpani = 1f; 
    }

    void Update()
    {
        toplamOyunSuresi += Time.deltaTime;
        zamanSayaci += Time.deltaTime;
        canZamanSayaci += Time.deltaTime; 

        if (canZamanSayaci >= canUretimSuresi)
        {
            if (canPrefab != null)
                Instantiate(canPrefab, new Vector3(dogumX, Random.Range(canMinY, canMaxY), 0f), canPrefab.transform.rotation);
            canZamanSayaci = 0f; 
        }

        if (zamanSayaci >= siradakiBeklemeSuresi)
        {
            bool tunelGeldiMi = EngelTipiSecVeYarat();
            zamanSayaci = 0f;
            ZamanlamayiBelirle(); 
            
            if (tunelGeldiMi)
                siradakiBeklemeSuresi += 2.0f;
        }
    }

    bool EngelTipiSecVeYarat()
    {
        bool tunelAtildi = false;
        int rastgeleSayi = Random.Range(0, 100);

        // 1. Diken Tuzağı (%20 ihtimal)
        if (rastgeleSayi < 20) 
        {
            bool tavanMi = Random.Range(0, 2) == 1;
            GameObject secilenDiken = tavanMi ? diken2Prefab : diken1Prefab;

            if (secilenDiken != null) 
            {
                // Tavan dikeni 4.45f, zemin ise -2.15f yükseklikte başlatılıyor
                float yPozisyonu = tavanMi ? 4.45f : -2.15f;
                Instantiate(secilenDiken, new Vector3(dogumX, yPozisyonu, 0f), secilenDiken.transform.rotation);
            }
            else
            {
                NormalEngelYarat();
            }
        }
        // 2. Daralan Tünel (%30 ihtimal - %10 Artırıldı)
        else if (rastgeleSayi < 50) 
        {
            if (daralanTunelPrefab != null && (toplamOyunSuresi - sonTunelZamani) > nefesAlmaSuresi) 
            {
                Instantiate(daralanTunelPrefab, new Vector3(dogumX, 0f, 0f), daralanTunelPrefab.transform.rotation);
                sonTunelZamani = toplamOyunSuresi; 
                tunelAtildi = true;
            }
            else 
            {
                NormalEngelYarat();
            }
        }
        // 3. Çift Engel (%20 ihtimal)
        else if (rastgeleSayi < 70) 
        {
            if (engelPrefab != null) {
                float rastgeleY = FarkliYPozisyonuBul();
                Instantiate(engelPrefab, new Vector3(dogumX, rastgeleY, 0f), engelPrefab.transform.rotation);
                float mesafe = 3.9f;
                float ikinciY = (rastgeleY - mesafe >= minY) ? (rastgeleY - mesafe) : (rastgeleY + mesafe);
                Instantiate(engelPrefab, new Vector3(dogumX, ikinciY, 0f), engelPrefab.transform.rotation);
            }
        }
        // 4. Tek Engel (%30 ihtimal - Dengede kalması için %10 azaltıldı)
        else 
        {
            NormalEngelYarat();
        }

        return tunelAtildi;
    }

    void NormalEngelYarat()
    {
        if (engelPrefab == null) return;
        float rastgeleY = FarkliYPozisyonuBul();
        Instantiate(engelPrefab, new Vector3(dogumX, rastgeleY, 0f), engelPrefab.transform.rotation);
    }

    float FarkliYPozisyonuBul()
    {
        float yeniY = Random.Range(minY, maxY);
        int guvenlikSayaci = 0;
        while (Mathf.Abs(yeniY - sonUretilenY) < 1.5f && guvenlikSayaci < 10)
        {
            yeniY = Random.Range(minY, maxY);
            guvenlikSayaci++;
        }
        sonUretilenY = yeniY; 
        return yeniY;
    }

    void ZamanlamayiBelirle()
    {
        siradakiBeklemeSuresi = Random.Range(0.7f, 1.2f); 
    }

    public void ZorluguBirKademeArtir() => globalZorlukCarpani += 0.30f; 
    public static void CanAlindigindaHizlandir() => globalZorlukCarpani += 0.1f; 
}