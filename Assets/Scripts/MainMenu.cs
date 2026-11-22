using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject missionSelectScreen;

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Level01");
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
