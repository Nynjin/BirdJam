using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject settingsMenu;
    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        root.Q<Button>("PlayButton").clicked += PlayGame;
        root.Q<Button>("OptionsButton").clicked += OpenOptionsMenu;
        root.Q<Button>("QuitButton").clicked += QuitGame;
    }

    private void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    private void OpenOptionsMenu()
    {
        settingsMenu.SetActive(true);
        gameObject.SetActive(false);
        //SceneManager.LoadScene("OptionsScene");
    }

    private void PlayGame()
    {
        //SceneManager.LoadScene("LevelOne");
    }

}
