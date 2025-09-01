using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 10f;

    [Header ("Jump Settings")]
    [SerializeField] private float jumpForce = 11f;
    [SerializeField] private float doubleJumpMultiplier = 0.64f;
    private float movementX;

    private Rigidbody2D rigidbody2D;

    private SpriteRenderer spriteRenderer;

    private Animator animator;
    private string WALK_ANIMATION = "Walk";
    private string GROUND_TAG = "Ground";
    private string ENEMY_TAG = "Enemy";

    private bool isGrounded;
    private bool jumpCommandReceived= false;
    private bool doubleJump = false;
    private bool isFirstJump = true; 

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>(); 
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rigidbody2D == null)
        {
            Debug.LogError("Player GameObject'inde Rigidbody2D bulunamadý!");
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMoveKeyboard();
        AnimatePlayer();

        if (isGrounded)
        {
            doubleJump = true;
            isFirstJump = true; 
        }
        // Zýplama giriþini Update'te algýlýyoruz
        if (Input.GetButtonDown("Jump")) // Zýplama tuþuna basýldý mý?
        {
            if (isGrounded) // Eðer yerdeysen (ilk zýplama)
            {
                doubleJump = false;
                jumpCommandReceived = true;
                isFirstJump = true;
                Debug.Log("First Jump!");

            }
            else if (doubleJump) // Yerde deðiliz ama çift zýplama hakkýmýz var (ikinci zýplama)
            {
                doubleJump = false; // Ýkinci zýplamayý kullandýktan sonra hakký kaldýr
                jumpCommandReceived = true;
                isFirstJump=false;
                Debug.Log("Double Jump!");
            }
        }

    }

    private void FixedUpdate()
    {
        PlayerJump();
    }

    void PlayerMoveKeyboard() {

        movementX = Input.GetAxisRaw("Horizontal");

        transform.position += new Vector3(movementX, 0f, 0f) * Time.deltaTime * moveForce;

    }

    void AnimatePlayer()
    {
        if(movementX > 0 ) //sag tarafa gidiyorsa
        {
            animator.SetBool (WALK_ANIMATION, true);
            spriteRenderer.flipX = false;

        } else if (movementX < 0) //sol tarafa gidiyorsa
        {
            animator.SetBool(WALK_ANIMATION, true);
            spriteRenderer.flipX = true;
        }
        else
        {
            animator.SetBool(WALK_ANIMATION, false);
        }
    }

    void PlayerJump()
    {
        if (jumpCommandReceived) // Eðer zýplama komutu alýnmýþsa
        {
            float jumpPower;
            if (isFirstJump) { 
                jumpPower = jumpForce;
                Debug.Log($"Applying FIRST jump: {jumpPower}");
            }
            else
            {
                jumpPower = jumpForce * doubleJumpMultiplier;
                Debug.Log($"Applying DOUBLE jump: {jumpPower} (Base: {jumpForce} * Multiplier: {doubleJumpMultiplier})");
            }
                // Zýplama kuvvetini uygula
                rigidbody2D.AddForce(new Vector2(0f, jumpPower), ForceMode2D.Impulse);

            // Zýpladýktan sonra bayraðý sýfýrla ve yerde olmadýðýný belirt
            jumpCommandReceived = false;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(GROUND_TAG))
        {
            isGrounded = true;
            doubleJump = false;
        }

        if (collision.gameObject.CompareTag(ENEMY_TAG))
        {
            // Oyuncunun pozisyonunu kontrol et
            float playerY = transform.position.y;
            float enemyY = collision.transform.position.y;

            // Eðer oyuncu düþmanýn üstündeyse
            if (playerY > enemyY + 0.3f)
            {
                // Düþman zaten kendi kodunda kendini yok edecek
                // Burada hiçbir þey yapma, sadece zýplama ver
                rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, jumpForce);
            }
            else
            {
                // Yandan çarpma - oyuncuyu yok et
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(GROUND_TAG))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(GROUND_TAG))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(ENEMY_TAG))
        {
            // Trigger durumunda da ayný kontrol
            float playerY = transform.position.y;
            float enemyY = collision.transform.position.y;

            if (playerY > enemyY + 0.5f)
            {
                // Üstten gelme - hiçbir þey yapma
                rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, jumpForce);
            }
            else
            {
                // Yandan çarpma - oyuncuyu yok et
                Destroy(gameObject);
            }
        }
    }   

}
