using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

    public void SaveScores() 
    {
        int[] top10 = new int[10];

        for (int i = 0; i < top10.Length; i++)
        {
            if(score > PlayerPrefs.GetInt("Top" + i))
            {
                PlayerPrefs.SetInt("Top"+i, score);
                break;
            }
        }
    }

    public int[] GetTopScores()
    {
        int[] top10 = new int[10];
        for (int i = 0; i < top10.Length; i++)
        {
            top10[i] = PlayerPrefs.GetInt("Top" + i);
        }
        return top10;
    }
}
