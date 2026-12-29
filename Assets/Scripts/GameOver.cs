using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public TextMeshProUGUI pointsText;
    public GameObject PlayerObject;
    private PlayerMovement Player_Script;

    void Start()
    {
        Player_Script = PlayerObject.GetComponent<PlayerMovement>();
    }

    public void Setup(int Enemy_score, int Collection_score, bool win)
    {
        gameObject.SetActive(true); //activate the hiding screen
        float final_score = Enemy_score + Collection_score; //add two numbers together become the score
        if(win==true)
        {
            float RandomRate = Random.Range(1.0f, 2.0f); // if winning the games, award a ramdom multiplier to the fianl_score
            final_score = final_score * RandomRate;
            pointsText.text = "Your Final Point Is ("+ Enemy_score.ToString() + " (Enemy) + " + Collection_score.ToString() + " (Collection)) * " + RandomRate.ToString() + " (Random from 1.0f to 2.0f) = " + final_score.ToString() + " Points";
        }
        else
        {
            pointsText.text = "Your Final Point Is " + Enemy_score.ToString() + " (Enemy) + " + Collection_score.ToString() + " (Collection) = " + final_score.ToString() + " Points";
        }
        Time.timeScale = 0f; //stop the game
    }

    public void RestartButton()
    {
        Player_Script.gameover = false; //terminate the state of GameOver and allow next GameOver
        SceneManager.LoadScene("SampleScene");
    }

    public void quit()
    {
        Application.Quit(); //Quit the game
    }
}
