using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class ScoreUI : MonoBehaviour
{
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        root.Q<Button>("Replay").clicked += GameManager.Instance.Replay;
        root.Q<Button>("Menu").clicked += ReturnMenu;

        root.Q<Label>("ScoreValue").text = GameManager.Instance.GetScore().ToString();
        if (GameManager.Instance.IsTopScore())
            NewTopScore();
        GameManager.Instance.SaveScores();
    }

    private void NewTopScore()
    {
        throw new NotImplementedException();
    }

    private void ReturnMenu()
    {
        SceneManager.LoadScene(0);
    }
}
