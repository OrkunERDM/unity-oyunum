using UnityEngine;
using TMPro;
using LootLocker.Requests;

public class LiderlikYonetici : MonoBehaviour
{
    [Header("LootLocker Ayarları")]
    public string leaderboardKey = "en_yuksek_skorlar"; 
    
    [Header("Arayüz")]
    public TMP_Text skorTablosuText; 

    // YENİ: Hem skoru yollayan hem de sonucunu bekleyip tabloyu çeken birleştirilmiş fonksiyon
    public void SkoruSunucuyaGonderVeTabloyuCek(int oyuncuSkoru)
    {
        // Eğer misafirse skoru yollama, sadece tabloyu gösterip çık
        if (PlayerPrefs.GetInt("MisafirModu", 0) == 1)
        {
            TabloyuEkranaGetir();
            return; 
        }

        LootLockerSDKManager.SubmitScore("", oyuncuSkoru, leaderboardKey, (response) =>
        {
            if (response.success)
            {
                Debug.Log("Yeni skor başarıyla kaydedildi!");
            }
            else
            {
                Debug.Log("Skor kaydedilemedi: " + response.errorData.message);
            }
            
            // İŞTE ÇÖZÜM: Skor sunucuya kaydolduğu AN tabloyu ekrana çekiyoruz
            TabloyuEkranaGetir();
        });
    }

    public void TabloyuEkranaGetir()
    {
        if (skorTablosuText == null) return;
        
        skorTablosuText.text = "Sıralama güncelleniyor...\n";

        LootLockerSDKManager.GetScoreList(leaderboardKey, 10, 0, (response) =>
        {
            if (response.success)
            {
                string tabloMetni = "<size=120%><color=#FFD700><b>🏆 İLK 10 EFSANE 🏆</b></color></size>\n\n";
                LootLockerLeaderboardMember[] uyeler = response.items;

                for (int i = 0; i < uyeler.Length; i++)
                {
                    string oyuncuIsmi = uyeler[i].player.name;
                    if (string.IsNullOrEmpty(oyuncuIsmi)) oyuncuIsmi = "Gizemli Oyuncu";

                    tabloMetni += $"<b>{uyeler[i].rank}.</b> {oyuncuIsmi} <color=#00FF00><b>Skor: {uyeler[i].score}</b></color>\n";
                }

                skorTablosuText.text = tabloMetni;
            }
            else
            {
                skorTablosuText.text = "<color=red>Tabloya ulaşılamadı.</color>";
            }
        });
    }
}