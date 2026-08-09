using UnityEngine;

public class DikenHareketi : MonoBehaviour
{
    public float solaGidisHizi = 10f; // Hızı buradan ayarlayabilirsin

    void Start()
    {
        // YENİ EKLENEN SATIR: Dikenin boyutunu (Scale) zorla X:2, Y:2, Z:2 yapar!
        transform.localScale = new Vector3(2f, 2f, 2f);

        // KUTUCUK YOK: Kod objenin yüksekliğine bakıp kim olduğunu kendi anlıyor!
        if (transform.position.y > 1f) 
        {
            // Eğer obje yukarıda (tavanda) doğduysa kesinlikle AŞAĞI baksın
            transform.rotation = Quaternion.Euler(0, 0, -90); 
        }
        else 
        {
            // Eğer obje aşağıda (zeminde) doğduysa kesinlikle YUKARI baksın
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
    }

    void Update()
    {
        // Obje dünyadaki "Sol" yöne doğru kaysın
        transform.Translate(Vector3.left * solaGidisHizi * Time.deltaTime, Space.World);
        
        // Ekranda iyice sola gidip kameradan çıkınca objeyi sil
        if (transform.position.x < -25f) 
        {
            Destroy(gameObject);
        }
    }
}