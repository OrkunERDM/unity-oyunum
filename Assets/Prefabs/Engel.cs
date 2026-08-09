using UnityEngine;

public class Engel : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float solaGidisHizi = 45f; 
    public float silinmeNoktasiX = -15f; 

    void Update()
    {
        // Engeli sürekli sola (Vector3.left) doğru hareket ettir
        transform.Translate(Vector3.left * solaGidisHizi * Time.deltaTime);

        // Engel ekranın solundan tamamen çıktıysa sahnede kalabalık yapmaması için yok et
        if (transform.position.x < silinmeNoktasiX)
        {
            Destroy(gameObject); 
        }
    }

    // DİKKAT: OnCollisionEnter2D kısmı tamamen silindi!
    // Artık çarpışmaları sadece TopKontrol.cs yönetecek.
}