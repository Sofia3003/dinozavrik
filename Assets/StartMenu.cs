using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;
    [SerializeField] private Player player;

    private void Start()
    {
        startPanel.SetActive(true);
        player.enabled = false;
        Time.timeScale = 0f;
    }

    public void StartLevel1()
    {
        startPanel.SetActive(false);
        player.enabled = true;
        Time.timeScale = 1f;
    }

    public void StartLevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TextScene");
    }
}