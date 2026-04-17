using UnityEngine;

public class ShellBreathController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private shellcontroller shell;   
    [SerializeField] private BreathInput breathInput; 

    private bool wasInhaling = false;
    private bool wasExhaling = false;

    void Update()
    {
        if (shell == null || breathInput == null)
            return;

       
        if (breathInput.IsInhaling && !wasInhaling)
        {

            CloseShell();
        }

       
        if (breathInput.IsExhaling && !wasExhaling)
        {
            OpenShell(); 
        }

        wasInhaling = breathInput.IsInhaling;
        wasExhaling = breathInput.IsExhaling;
    }

    void OpenShell()
    {
       
        shell.SendMessage("OnTriggerEnter2D",
            GetDummyCollider(), SendMessageOptions.DontRequireReceiver);
    }

    void CloseShell()
    {
        
        shell.SendMessage("OnTriggerExit2D",
            GetDummyCollider(), SendMessageOptions.DontRequireReceiver);
    }

   
    Collider2D GetDummyCollider()
    {
        return GameObject.FindGameObjectWithTag("Player")
            ?.GetComponent<Collider2D>();
    }
}
