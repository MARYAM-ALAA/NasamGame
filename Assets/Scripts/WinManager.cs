using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class WinManager : MonoBehaviour
{
    public GameObject winCanvas;
    public AudioSource winSound;

    [Header("Win Condition")]
    [SerializeField] private int killsRequiredToWin = 3;

    [Header("Next Scene")]
    [SerializeField] private float delayBeforeNextScene = 2f;
    [SerializeField] private bool loadNextSceneInBuildIndex = true;
    [SerializeField] private int nextSceneBuildIndex = 0; // يتستخدم لو loadNextSceneInBuildIndex = false

    private bool _winTriggered = false;

    void Start()
    {
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        ScoreManager.OnScoreChanged += CheckWinCondition;
    }

    private void OnDisable()
    {
        ScoreManager.OnScoreChanged -= CheckWinCondition;
    }

    private void CheckWinCondition(int currentScore)
    {
        if (currentScore >= killsRequiredToWin)
        {
            ShowWinScreen();
        }
    }

    public void ShowWinScreen()
    {
        if (_winTriggered) return;
        _winTriggered = true;

        if (winCanvas != null) winCanvas.SetActive(true);
        if (winSound != null) winSound.Play();

        // لو هتوقفي الزمن، استخدمي Realtime delay
        Time.timeScale = 0f;

        StartCoroutine(LoadNextSceneAfterDelay());
    }

    private IEnumerator LoadNextSceneAfterDelay()
    {
        // ✅ يتأثرش بـ timeScale
        yield return new WaitForSecondsRealtime(delayBeforeNextScene);

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int targetIndex = loadNextSceneInBuildIndex ? currentIndex + 1 : nextSceneBuildIndex;

        // Safety: لو مفيش Scene بعديها في Build Settings
        if (targetIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogWarning($"No next scene found in Build Settings. TargetIndex={targetIndex}");
            Time.timeScale = 1f;
            yield break;
        }

        Time.timeScale = 1f; // رجّعي الزمن قبل التحميل
        SceneManager.LoadScene(targetIndex);
    }
}
