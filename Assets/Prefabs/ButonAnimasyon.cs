using UnityEngine;
using UnityEngine.EventSystems; // Fare/Parmak dokunuşlarını algılamak için bu şart!

// IPointerDownHandler ve IPointerUpHandler bize butona basılma anını yakalama gücü verir
public class ButonAnimasyon : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 normalBoyut;

    void Start()
    {
        // Oyun başlarken butonun orijinal boyutunu hafızaya alıyorum
        normalBoyut = transform.localScale;
    }

    // Fareyle TIKLANDIĞI (veya telefonda dokunulduğu) an
    public void OnPointerDown(PointerEventData eventData)
    {
        // Butonu orijinal boyutunun %90'ına küçült (içine göçme hissi)
        transform.localScale = normalBoyut * 0.9f; 
    }

    // Fare (veya parmak) ÇEKİLDİĞİ an
    public void OnPointerUp(PointerEventData eventData)
    {
        // Orijinal boyutuna geri şişir
        transform.localScale = normalBoyut;
    }
}
