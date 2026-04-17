using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public AudioSource cheersAudio; 

   
    public void LoadFirstScene()
    {
       
        if (cheersAudio != null && cheersAudio.isPlaying)
        {
            cheersAudio.Stop();
        }

        
        SceneManager.LoadScene("Balloon"); 
    }
}
