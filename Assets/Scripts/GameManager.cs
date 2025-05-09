using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private static GameManager instance = null;
    public static GameManager Instance => instance;

    private BirdController birdController;
    private int score;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
        score = 0;
    }

    
    // Start is called before the first frame update
    void Start()
    {
        birdController = GameObject.FindFirstObjectByType<BirdController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void StartGame()
    {
        //Start timmer
    }

    public void AddPoints(int points)
    {
        score += points;
        Debug.Log("Actual Score: " + score);
    }
}
