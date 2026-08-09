using UnityEngine;

public class CanObjesi : MonoBehaviour
{
    public float hiz = 20f; 

    void Update()
    {
        // Oyun zorlaştıkça bu da hızlanacak
        transform.Translate(Vector3.left * hiz * EngelYaratici.globalZorlukCarpani * Time.deltaTime);
        
        if (transform.position.x < -15f) Destroy(gameObject);
    }
}
