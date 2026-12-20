using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private string nextSceneName = "Level2";

    private void Awake()
    {
        levelCompletePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player == null || levelCompletePanel.activeSelf)
            return;

        player.enabled = false;
        Time.timeScale = 0f;
        levelCompletePanel.SetActive(true);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}