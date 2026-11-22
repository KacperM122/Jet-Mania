using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject missionSelectScreen;
    public GameObject missionDetails;

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Level01");
    }

    public void ShowLevelDescription()
    {
        titleScreen.SetActive(false);
        missionSelectScreen.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ShowMissionDecription()
    {
        missionDetails.SetActive(true);
    }
}
