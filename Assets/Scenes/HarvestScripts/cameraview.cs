using UnityEngine;

public class cameraview : MonoBehaviour
{

    public GameObject cameratarget;
    private Transform t;
    void Start()
    {
        
    }

   
    void Update()
    {
        t = cameratarget.transform;
        transform.position = new Vector3(t.position.x, t.position.y, transform.position.z);
        
    }
}
