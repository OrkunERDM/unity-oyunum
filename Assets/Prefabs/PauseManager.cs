using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuUI; 
    
    // YENİ: Oyun sonu/Sıralama ekranını kontrol etmek için
    public GameObject gameOverPaneli; 
    
    public static bool isPaused = false; 

    void Start()
    {
        pauseMenuUI.SetActive(false); 
        Time.timeScale = 1f;          
        isPaused = false;
    }

    void Update()
    {
        // YENİ: Eğer oyun sonu/sıralama paneli aktifse, aşağıdaki kodları hiç okuma (ESC'yi iptal et)
        if (gameOverPaneli != null && gameOverPaneli.activeSelf)
        {
            return; 
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                DevamEt();
            }
            else
            {
                Durdur();
            }
        }
    }

    public void DevamEt()
    {
        pauseMenuUI.SetActive(false); 
        Time.timeScale = 1f;          
        isPaused = false;             
    }

    public void Durdur()
    {
        pauseMenuUI.SetActive(true);  
        Time.timeScale = 0f;          
        isPaused = true;              
    }
}