using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;


public class BallOnTree : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool hasFallen = false;
    private bool hasPlayedSound = false;

    public AudioSource audioSource;
    public float rollSpeed = 2f; 
    public float rollTime = 3f;  

    [Header("Winner Scene")]
    public string winnerSceneName = "winnerballon";
    public float delayBeforeWinScene = 2f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true; 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasFallen && collision.gameObject.CompareTag("Player"))
        {
            DropBall();
        }
    }

    void DropBall()
    {
        hasFallen = true;
        rb.isKinematic = false; 

        
        StartCoroutine(RollAndStop());
    }

    IEnumerator RollAndStop()
    {
        float timer = 0f;

        rb.linearVelocity = new Vector2(rollSpeed, rb.linearVelocity.y);

        while (timer < rollTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.isKinematic = true;

        
        PlayWinSound();

       
        yield return new WaitForSeconds(delayBeforeWinScene);
        SceneManager.LoadScene(winnerSceneName);
    }


    void PlayWinSound()
    {
        if (!hasPlayedSound && audioSource)
        {
            hasPlayedSound = true;

            
            audioSource.transform.parent = null; 
            DontDestroyOnLoad(audioSource.gameObject);

            audioSource.Play();
        }
    }

}
