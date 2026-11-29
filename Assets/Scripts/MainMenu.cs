using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject missionSelectScreen;

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ShowLevelSelection()
    {
        titleScreen.SetActive(false);
        missionSelectScreen.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ShowMissionDetails(GameObject details)
    {
        details.SetActive(true);
    }
}
