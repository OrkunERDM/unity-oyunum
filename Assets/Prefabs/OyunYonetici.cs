using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;

public class OyunYonetici : MonoBehaviour
{
    [Header("Arayüz Ayarları")]
    public TextMeshProUGUI skorYazisi; 
    // Süre yazısı arayüzden tamamen kaldırıldı.
    public GameObject gameOverPaneli;

    [Header("Oyun Değerleri")]
    private int skor = 0;
    private bool oyunBitti = false;

    void Start()
    {
        Time.timeScale = 1f;
        GuncelleUI();
    }

    void Update()
    {
        if (oyunBitti) return;

        // Süre sayacı tamamen silindi. Oyun artık sonsuz döngüde!
    }

    public void SkoruArttir(int artis)
    {
        skor += artis;
        GuncelleUI();
    }

    void GuncelleUI()
    {
        if (skorYazisi != null) skorYazisi.text = skor.ToString();
    }

    public void OyunuBitir()
    {
        oyunBitti = true;
        Time.timeScale = 0f;
        if (gameOverPaneli != null) gameOverPaneli.SetActive(true);

        LiderlikYonetici liderlik = Object.FindFirstObjectByType<LiderlikYonetici>();
        
        if (liderlik != null)
        {
            // ARTIK TEK KOMUTLA HEM GÖNDERİP HEM BEKLEYİP HEM LİSTEYİ ÇEKİYORUZ
            liderlik.SkoruSunucuyaGonderVeTabloyuCek(skor);
        }
    }

    public void TekrarOyna()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}