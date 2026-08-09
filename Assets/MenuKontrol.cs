using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuKontrol : MonoBehaviour
{
    public void OyunaBasla()
    {
        // 1. Önce butona tıklandığını Console'a yazdırarak test edelim
        Debug.Log("BAŞLA BUTONUNA BASILDI! Sahne yükleniyor...");

        // 2. Eğer oyun zamanı donuk kaldıysa, kilidini açıp normale (1f) döndürelim
        Time.timeScale = 1f;

        // 3. 1 Numaralı sahneyi (Oyunu) yükle
        SceneManager.LoadScene(1);
    }
}