using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TMP_Dropdown levelDropdown;

    void Start()
    {
        levelDropdown.ClearOptions();

        for (int i = 1; i <= 50; i++)
        {
            levelDropdown.options.Add(
                new TMP_Dropdown.OptionData("Level " + i)
            );
        }

        levelDropdown.value = 0;
        levelDropdown.RefreshShownValue();
    }

    public void PlayGame()
    {
        int selectedLevel = levelDropdown.value + 1;

        PlayerPrefs.SetInt("SelectedLevel", selectedLevel);

        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}