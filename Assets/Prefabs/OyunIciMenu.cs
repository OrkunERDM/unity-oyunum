using UnityEngine;
using UnityEngine.SceneManagement;

public class OyunIciMenu : MonoBehaviour
{
    // Butona basıldığında çalışacak fonksiyon
    public void AnaMenuyeDon()
    {
        Debug.Log("Ana Menüye Dönülüyor...");
        // Build Settings'te 0. sırada AnaMenu sahnemiz var
        SceneManager.LoadScene(0); 
    }
}