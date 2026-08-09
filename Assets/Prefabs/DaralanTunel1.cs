using UnityEngine;

public class DaralanTunel : MonoBehaviour
{
    [Header("İleri Gidiş Ayarları")]
    public float solaGidisHizi = 10f; // 35 mermi gibiydi, 10 normale çektik!
    public float silinmeNoktasiX = -15f; 

    [Header("Asansör (Aşağı-Yukarı) Ayarları")]
    public float dikeyHiz = 3f; 
    public float dikeyMesafe = 2.5f; 
    
    private float baslangicY;
    private float canlanmaZamani; 

    void Start()
    {
        // Tünelin doğduğu ilk yüksekliği hafızaya alıyoruz
        baslangicY = transform.position.y;
        
        // Her tünel kendi dalga ritmine sahip olsun diye doğduğu anı kaydediyoruz
        canlanmaZamani = Time.time; 
    }

    void Update()
    {
        // X ve Y hareketini tek bir satırda, titreme yapmadan birleştiriyoruz
        float yeniX = transform.position.x - (solaGidisHizi * Time.deltaTime);
        float yeniY = baslangicY + Mathf.Sin((Time.time - canlanmaZamani) * dikeyHiz) * dikeyMesafe;

        // Objeye tek seferde temiz bir şekilde pozisyonunu veriyoruz
        transform.position = new Vector3(yeniX, yeniY, transform.position.z);

        // Ekrandan çıkınca silinme
        if (transform.position.x < silinmeNoktasiX)
        {
            Destroy(gameObject);
        }
    }
}