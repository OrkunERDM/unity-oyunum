using UnityEngine;

public class KayanYazi : MonoBehaviour
{
    public float yukselmeHizi = 2f;
    public float silinmeSuresi = 1f; // 1 saniye ekranda kalıp yok olacak

    void Start()
    {
        // Ben doğduğum an sayacı başlat, 1 saniye sonra beni uzaydan sil
        Destroy(gameObject, silinmeSuresi); 
    }

    void Update()
    {
        // Sürekli olarak yukarı doğru süzül
        transform.Translate(Vector3.up * yukselmeHizi * Time.deltaTime); 
    }
}