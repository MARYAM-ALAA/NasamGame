using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Header("Shells")]
    public shellcontroller[] allShells;

    [Header("Scene")]
    public string nextSceneName = "diverwin";

    private bool sceneLoaded = false;

    void Update()
    {
        if (sceneLoaded)
            return;

        if (AllPearlsTaken())
        {
            sceneLoaded = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    bool AllPearlsTaken()
    {
        if (allShells == null || allShells.Length == 0)
            return false;

        foreach (var shell in allShells)
        {
            if (shell == null || shell.pearl == null)
                return false;

            if (shell.pearl.activeInHierarchy)
                return false;
        }

        return true;
    }
}
