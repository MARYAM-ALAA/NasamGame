using UnityEngine;

public class FishplayerMovement : MonoBehaviour
{
    private Rigidbody2D reg;
    int speed = 5;
    int jump = 20;


    public GameObject ocean;
    public GameObject underwater;
    public GameObject Wall;
    public GameObject maincamera;
    public BreathingTimer breathingTimer;
    public AudioSource fishes;

    private bool canMove = true;
    public void SetCanMove(bool value) => canMove = value;

    void Update()
    {
        if (!canMove) return;

        reg = GetComponent<Rigidbody2D>();

        int x = 0;
        int y = 0;

        if (Input.GetKey("right"))
        {
            x = speed;
            transform.localScale = new Vector3(2.5f, 2.5f, 1);
            ocean.transform.position += Vector3.left * speed * Time.deltaTime;
            underwater.transform.position += Vector3.left * speed * Time.deltaTime;
            Wall.transform.position += Vector3.left * speed * Time.deltaTime;
            maincamera.transform.position += Vector3.right * speed * Time.deltaTime;

        }
        else if (Input.GetKey("left"))
        {
            x = -speed;
            transform.localScale = new Vector3(-2.5f, 2.5f, 1);
            ocean.transform.position += Vector3.right * speed * Time.deltaTime;
            underwater.transform.position += Vector3.right * speed * Time.deltaTime;
            Wall.transform.position += Vector3.right * speed * Time.deltaTime;
            maincamera.transform.position += Vector3.left * speed * Time.deltaTime;

        }
        if (Input.GetKey("up"))
        {
            y = jump;
        }
        else if (Input.GetKey("down"))
        {
            y = -jump;
        }
        reg.AddForce(new Vector2(x, y));




    }


}