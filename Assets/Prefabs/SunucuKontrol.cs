using UnityEngine;
using TMPro;
using LootLocker.Requests;
using UnityEngine.SceneManagement;

public class SunucuKontrol : MonoBehaviour
{
    public TMP_InputField isimKutusu;
    public TMP_InputField sifreKutusu;
    
    [Header("Ekrana Verilecek Uyarılar")]
    public TMP_Text uyariMesaji; 

    private bool islemDevamEdiyor = false;

    void Start()
    {
        // Hafızada kayıtlı bir hesap varsa (Sadece bilgileri doldur, zorla girme)
        if (PlayerPrefs.HasKey("KayitliIsim") && PlayerPrefs.HasKey("KayitliSifre"))
        {
            string kayitliIsim = PlayerPrefs.GetString("KayitliIsim");
            string kayitliSifre = PlayerPrefs.GetString("KayitliSifre");

            // Kayıtlı bilgileri ekrandaki kutulara otomatik yazdır
            isimKutusu.text = kayitliIsim;
            sifreKutusu.text = kayitliSifre;

            MesajGoster("Tekrar hoş geldin " + kayitliIsim + "! Giriş yapmak için butona tıkla veya bilgilerini değiştir.");
        }
        else
        {
            MesajGoster("Lütfen giriş yapın, kayıt olun veya misafir olarak devam edin.");
        }
    }

    // --- GİRİŞ YAPMA BUTONU ---
    public void SistemeGirisYap()
    {
        if (islemDevamEdiyor) return; 
        islemDevamEdiyor = true;

        MesajGoster("Giriş yapılıyor, lütfen bekleyin...");

        string username = isimKutusu.text.Replace("\n", "").Replace("\r", "").Trim();
        string password = sifreKutusu.text.Replace("\n", "").Replace("\r", "").Trim();

        if (string.IsNullOrEmpty(username) || username.Length < 3) {
            MesajGoster("HATA: Kullanıcı adı en az 3 karakter olmalıdır."); 
            islemDevamEdiyor = false; 
            return; 
        }

        string guvenliIsim = username.ToLower().Replace(" ", "").Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i").Replace("ö", "o").Replace("ş", "s").Replace("ü", "u");
        string fakeEmail = guvenliIsim + "@fluxball.com";

        LootLockerSDKManager.WhiteLabelLogin(fakeEmail, password, true, (loginResponse) =>
        {
            if (loginResponse.success)
            {
                // Giriş başarılıysa yeni bilgileri hafızada güncelle
                PlayerPrefs.SetInt("MisafirModu", 0); 
                PlayerPrefs.SetString("KayitliEmail", fakeEmail);
                PlayerPrefs.SetString("KayitliSifre", password);
                PlayerPrefs.SetString("KayitliIsim", username);
                PlayerPrefs.Save();

                MesajGoster("Giriş başarılıdır. Oyun dünyasına geçiliyor...");
                OturumuBaslatVeİsmiKaydet(username);
            }
            else
            {
                islemDevamEdiyor = false; 
                MesajGoster("HATA: Kullanıcı adı veya şifreniz hatalıdır.");
            }
        });
    }

    // --- YENİ KAYIT OLMA BUTONU ---
    public void YeniKayitOlustur()
    {
        if (islemDevamEdiyor) return; 
        islemDevamEdiyor = true;

        string username = isimKutusu.text.Replace("\n", "").Replace("\r", "").Trim();
        string password = sifreKutusu.text.Replace("\n", "").Replace("\r", "").Trim();

        if (string.IsNullOrEmpty(username) || username.Length < 3) {
            MesajGoster("HATA: Kullanıcı adı en az 3 karakter olmalıdır."); 
            islemDevamEdiyor = false;
            return; 
        }
        if (string.IsNullOrEmpty(password) || password.Length < 8) {
            MesajGoster("HATA: Şifreniz en az 8 karakter olmalıdır."); 
            islemDevamEdiyor = false;
            return;
        }

        string guvenliIsim = username.ToLower().Replace(" ", "").Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i").Replace("ö", "o").Replace("ş", "s").Replace("ü", "u");
        string fakeEmail = guvenliIsim + "@fluxball.com";

        LootLockerSDKManager.WhiteLabelSignUp(fakeEmail, password, (signUpResponse) =>
        {
            if (signUpResponse.success)
            {
                MesajGoster("Kayıt başarılıdır, giriş yapılıyor...");
                
                LootLockerSDKManager.WhiteLabelLogin(fakeEmail, password, true, (newLoginResponse) => {
                    if (newLoginResponse.success) {
                        
                        // Kayıt başarılıysa bilgileri hafızada güncelle
                        PlayerPrefs.SetInt("HesapAcildi", 1);
                        PlayerPrefs.SetInt("MisafirModu", 0); 
                        PlayerPrefs.SetString("KayitliEmail", fakeEmail);
                        PlayerPrefs.SetString("KayitliSifre", password);
                        PlayerPrefs.SetString("KayitliIsim", username);
                        PlayerPrefs.Save();

                        OturumuBaslatVeİsmiKaydet(username);
                    }
                    else {
                         islemDevamEdiyor = false;
                         MesajGoster("HATA: Kayıt olundu ancak giriş yapılamadı.");
                    }
                });
            }
            else
            {
                islemDevamEdiyor = false;
                if(signUpResponse.errorData.message.Contains("already exists"))
                    MesajGoster("HATA: Bu kullanıcı adı zaten mevcuttur.");
                else
                    MesajGoster("HATA: Kayıt işlemi gerçekleştirilemedi.");
            }
        });
    }

    // --- EKSİK OLAN VE DÜZELTİLEN KISIM BURASI ---
    public void MisafirOlarakGirisYap()
    {
        if (islemDevamEdiyor) return;
        islemDevamEdiyor = true;

        MesajGoster("Misafir modunda giriş yapılıyor...");

        LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (response.success)
            {
                PlayerPrefs.SetInt("MisafirModu", 1);
                PlayerPrefs.Save();
                SceneManager.LoadScene(1);
            }
            else
            {
                islemDevamEdiyor = false;
                MesajGoster("SUNUCU HATASI: Misafir oturumu açılamadı.");
            }
        });
    }

    private void OturumuBaslatVeİsmiKaydet(string gercekIsim)
    {
        LootLockerSDKManager.StartWhiteLabelSession((sessionResponse) =>
        {
            if (sessionResponse.success)
            {
                LootLockerSDKManager.SetPlayerName(gercekIsim, (nameResponse) =>
                {
                    if (nameResponse.success)
                    {
                        islemDevamEdiyor = false; 
                        SceneManager.LoadScene(1);
                    }
                    else
                    {
                        islemDevamEdiyor = false;
                        MesajGoster("HATA İSİM: " + nameResponse.errorData.message);
                    }
                });
            }
            else
            {
                 islemDevamEdiyor = false;
                 MesajGoster("SUNUCU HATASI: " + sessionResponse.errorData.message);
            }
        });
    }

    private void MesajGoster(string mesaj)
    {
        Debug.Log(mesaj);
        if (uyariMesaji != null)
        {
            if (mesaj.Contains("HATA") || mesaj.Contains("SUNUCU"))
            {
                uyariMesaji.text = "<color=red>" + mesaj + "</color>"; 
            }
            else
            {
                uyariMesaji.text = "<color=white>" + mesaj + "</color>";
            }
        }
    }

    public void CikisYap()
    {
        PlayerPrefs.DeleteKey("KayitliEmail");
        PlayerPrefs.DeleteKey("KayitliSifre");
        PlayerPrefs.DeleteKey("KayitliIsim");
        PlayerPrefs.SetInt("HesapAcildi", 0);
        PlayerPrefs.SetInt("MisafirModu", 0);
        PlayerPrefs.Save();
        
        isimKutusu.text = "";
        sifreKutusu.text = "";
        MesajGoster("Hesaptan çıkış yapıldı. Yeni giriş yapabilirsiniz.");
    }
}