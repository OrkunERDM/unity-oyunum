using UnityEngine;

public class Hareket : MonoBehaviour
{
    public float hiz = 5f;

    void Update()
    {
        // Klavyeden D tuşuna veya Sağ Ok'a basılırsa
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            // Konsola zorla yazı yazdırıyoruz
            Debug.Log("SAĞA BASILI TUTUYORUM!"); 
            // Translate yerine doğrudan pozisyonu zorla değiştiriyoruz
            transform.position += new Vector3(hiz * Time.deltaTime, 0, 0);
        }
        
        // Klavyeden A tuşuna veya Sol Ok'a basılırsa
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            Debug.Log("SOLA BASILI TUTUYORUM!");
            transform.position -= new Vector3(hiz * Time.deltaTime, 0, 0);
        }
    }
}