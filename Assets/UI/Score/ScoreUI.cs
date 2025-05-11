using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField]
    private float scaleDuration = 1f;

    private bool isScaling;
    private float scaleTimer = 0f;
    private Label scoreText;
    private VisualElement buttonContainer;
    private int score;
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        root.Q<Button>("Replay").clicked += GameManager.Instance.Replay;
        root.Q<Button>("Menu").clicked += ReturnMenu;
        buttonContainer = root.Q<VisualElement>("daBoutonnesse");
        scoreText = root.Q<Label>("ScoreValue");
        score = GameManager.Instance.GetScore();
        /*if (GameManager.Instance.IsTopScore())
            NewTopScore();*/
        GameManager.Instance.SaveScores();
    }

    private void Start()
    {
        isScaling = true;
    }
    private void Update()
    {
        if (isScaling) {
            scaleTimer += Time.deltaTime;
            float t = Mathf.Clamp01(scaleTimer / scaleDuration);
            float curveValue = scaleCurve.Evaluate(t);
            scoreText.text = Mathf.RoundToInt( (int)Mathf.Lerp(0, score, curveValue)).ToString();
            if (t >= 1f)
            {
                isScaling = false;
                buttonContainer.visible = true;
            }
        }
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
