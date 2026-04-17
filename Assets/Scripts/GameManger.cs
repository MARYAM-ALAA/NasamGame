using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Main Menu Settings")]
    [SerializeField] private string firstGameSceneName = "Game1"; // اكتبّي اسم أول Scene هتروحي لها
    [SerializeField] private int firstGameSceneBuildIndex = 1;    // بديل لو بتحبي بالأرقام

    [Header("Debug")]
    [SerializeField] private bool useSceneName = true; // لو true هيستخدم الاسم، لو false هيستخدم الـ build index

    // ---------- Main Menu Buttons ----------

    public void StartGame()
    {
        if (useSceneName)
        {
            if (string.IsNullOrEmpty(firstGameSceneName))
            {
                Debug.LogError("GameManager: firstGameSceneName is empty!");
                return;
            }

            SceneManager.LoadScene(firstGameSceneName);
        }
        else
        {
            SceneManager.LoadScene(firstGameSceneBuildIndex);
        }
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame called!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
