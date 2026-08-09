using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TopKontrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    [Header("Futbol Ayarları")]
    public Sprite futbolResmi;
    public PhysicsMaterial2D futbolFizik;

    [Header("Skor Ayarları")]
    public int ziplamaBasiSkor = 5; 

    [Header("Hareket Ayarları")]
    public float ziplamaGucu = 15f;
    
    [Header("Ekran Sınırları")]
    public float ustSinir = 4.5f; 
    public float altSinir = -4.5f;
    public float tavanItmeGucu = 20f; 

    [Header("Dönme Ayarları")]
    public float sabitDonmeHizi = 700f; 

    [Header("Efektler ve Sesler")]
    public GameObject yanmaEfektiPrefab; 
    public AudioClip yanmaSesi; 

    [Header("Can Sistemi Arayüzü")]
    public GameObject kalpUIPrefab; 
    public Transform canPaneli; 

    private int zorlukIcinSayac = 0; 
    
    private float olumsuzlukSayaci = 0f;
    private float canAlmaSayaci = 0f;

    // Paneldeki gizli/görünmez objeleri yok sayıp, 
    // SADECE kendi topladığımız kalpleri tuttuğumuz güvenli liste
    private List<GameObject> toplananKalpler = new List<GameObject>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (futbolResmi != null) sr.sprite = futbolResmi;
        if (futbolFizik != null) rb.sharedMaterial = futbolFizik;
        
        // Oyun başında listemizi tertemiz yapıyoruz
        toplananKalpler.Clear();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (olumsuzlukSayaci > 0f) olumsuzlukSayaci -= Time.deltaTime;
        if (canAlmaSayaci > 0f) canAlmaSayaci -= Time.deltaTime;

        if (transform.position.y < -5.5f)
        {
            OyunYonetici y = Object.FindFirstObjectByType<OyunYonetici>();
            if (y != null) y.OyunuBitir();
        }

        bool arayuzeTiklandi = false;
        
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            arayuzeTiklandi = true;
        }

        if (Input.touchCount > 0 && EventSystem.current != null)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                arayuzeTiklandi = true;
            }
        }

        if (!arayuzeTiklandi && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && transform.position.y < (ustSinir - 0.4f))
        {
            rb.linearVelocity = new Vector2(0f, 0f);
            rb.AddForce(Vector2.up * ziplamaGucu, ForceMode2D.Impulse);

            OyunYonetici y = Object.FindFirstObjectByType<OyunYonetici>();
            if (y != null) y.SkoruArttir(ziplamaBasiSkor); 

            zorlukIcinSayac += ziplamaBasiSkor;
            if (zorlukIcinSayac >= 300)
            {
                zorlukIcinSayac -= 300; 
                EngelYaratici ey = Object.FindFirstObjectByType<EngelYaratici>();
                if (ey != null) ey.ZorluguBirKademeArtir(); 
            }
        }

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        transform.Rotate(0, 0, -sabitDonmeHizi * Time.deltaTime);

        float sinirliY = Mathf.Clamp(transform.position.y, altSinir, ustSinir);
        transform.position = new Vector3(transform.position.x, sinirliY, transform.position.z);

        if (transform.position.y >= ustSinir)
        {
            rb.linearVelocity = new Vector2(0f, -tavanItmeGucu);
        }
    }

    private void OnTriggerEnter2D(Collider2D temas)
    {
        if (temas.gameObject.CompareTag("Can"))
        {
            if (canAlmaSayaci <= 0f)
            {
                CanKazan();
                canAlmaSayaci = 0.2f; 
            }
            
            temas.gameObject.SetActive(false); 
            Destroy(temas.gameObject); 
        }
        else if (temas.gameObject.CompareTag("Engel")) 
        {
            PatlaVeBitir(temas.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D temas)
    {
        if (temas.gameObject.CompareTag("Engel")) 
        {
            PatlaVeBitir(temas.gameObject);
        }
    }

    private void CanKazan()
    {
        if (kalpUIPrefab != null && canPaneli != null)
        {
            // Kalbi ekrana üret ve güvenli listemize ekle
            GameObject yeniKalp = Instantiate(kalpUIPrefab, canPaneli);
            toplananKalpler.Add(yeniKalp);

            // GÜNCELLEME: Kalp aldığımızda diğer koda bağlanıp oyunu hızlandırıyoruz!
            EngelYaratici.CanAlindigindaHizlandir();
        }
    }

    private void PatlaVeBitir(GameObject carpanEngel = null)
    {
        if (olumsuzlukSayaci > 0f) 
        {
            if (carpanEngel != null) 
            {
                carpanEngel.SetActive(false);
                Destroy(carpanEngel);
            }
            return; 
        }

        // GÜVENLİ KONTROL: Listemizde kendi topladığımız bir kalp var mı?
        if (toplananKalpler.Count > 0)
        {
            // Listemizin en sonundaki kalbi bul
            int sonKalpIndex = toplananKalpler.Count - 1;
            GameObject silinecekKalp = toplananKalpler[sonKalpIndex];
            
            // Onu listemizden çıkar ve sahneden yok et
            toplananKalpler.RemoveAt(sonKalpIndex);
            if (silinecekKalp != null) Destroy(silinecekKalp);
            
            olumsuzlukSayaci = 0.3f; 
            
            if (carpanEngel != null) 
            {
                carpanEngel.SetActive(false);
                Destroy(carpanEngel);
            }
            
            return; 
        }

        // EĞER LİSTEMİZ BOŞSA (Sadece kendi öz canımız kaldıysa) -> DİREKT ÖLÜM!
        if (yanmaEfektiPrefab != null) Instantiate(yanmaEfektiPrefab, transform.position, Quaternion.identity);
        if (yanmaSesi != null) AudioSource.PlayClipAtPoint(yanmaSesi, Camera.main.transform.position, 1f);

        rb.linearVelocity = Vector2.zero; 
        this.enabled = false; 

        OyunYonetici yonetici = Object.FindFirstObjectByType<OyunYonetici>();
        if (yonetici != null) yonetici.OyunuBitir(); 
    }
}