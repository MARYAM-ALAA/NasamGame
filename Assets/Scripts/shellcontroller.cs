using UnityEngine;
using System.Collections;

public class shellcontroller : MonoBehaviour
{
    public Sprite closedSprite;  
    public Sprite openSprite;     

    public GameObject pearl;      
    public AudioClip openSound;  
    public AudioClip closeSound;

    public float openDelay = 0.4f; 

    private SpriteRenderer sr;
    private AudioSource audioSource;
    private bool isOpen = false;
    private Coroutine routine;


    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        sr.sprite = closedSprite;
        pearl.GetComponent<SpriteRenderer>().enabled = false;
    }

    
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (routine != null)
                StopCoroutine(routine);

            routine = StartCoroutine(OpenShellSlow());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (routine != null)
                StopCoroutine(routine);

            CloseShell();
        }
    }

    IEnumerator OpenShellSlow()
    {
        yield return new WaitForSeconds(openDelay);

        if (isOpen)
            yield break;

        isOpen = true;
        sr.sprite = openSprite;
        pearl.GetComponent<SpriteRenderer>().enabled = true;

        audioSource.PlayOneShot(openSound);
    }

    void CloseShell()
    {
        if (!isOpen)
            return;

        isOpen = false;
        sr.sprite = closedSprite;
        pearl.GetComponent<SpriteRenderer>().enabled = false;

        audioSource.PlayOneShot(closeSound);
    }

    public bool IsOpen()
    {
        return isOpen;
    }
}
