using UnityEngine;

public class swimmermove : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    public AudioSource s1;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal"); 
        float moveY = Input.GetAxisRaw("Vertical");  

        movement = new Vector2(moveX, moveY).normalized;
        if (moveX < 0)
        {
            transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f); 
        }
        else if (moveX > 0)
        {
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f); 
        }
    }
    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("targets"))
        {
            shellcontroller shell =
                collision.gameObject.GetComponentInParent<shellcontroller>();

            if (shell != null && shell.IsOpen())
            {
                collision.gameObject.SetActive(false);
                s1.Play();
              
            }
        }
    }

}
