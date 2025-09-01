using UnityEngine;
public class Monster : MonoBehaviour
{
    [HideInInspector]
    public float speed;
    private Rigidbody2D rb;
    private bool isDestroyed = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isDestroyed)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed) return; // Çoklu çarpýþma korumasý

        if (collision.gameObject.CompareTag("Player"))
        {
            // Basit pozisyon kontrolü - hangisi daha yukarýda?
            float playerY = collision.transform.position.y;
            float monsterY = transform.position.y;

            // Oyuncu düþmanýn 0.5 birim üstündeyse = üstten çarpma
            if (playerY > monsterY + 0.5f)
            {
                isDestroyed = true; // Tekrar yok edilmeyi engelle
                                    // Oyuncuya zýplama ver (Mario tarzý)
                Rigidbody2D playerRb = collision.rigidbody;
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 8f);
                }
                Destroy(gameObject); // Düþmaný yok et
            }
            // Yandan çarpma durumunda hiçbir þey yapma (oyuncu kendi kodunda ölecek)
        }
    }
}