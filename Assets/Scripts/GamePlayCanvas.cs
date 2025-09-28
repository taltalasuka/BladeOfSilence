using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePlayCanvas : MonoBehaviour
{
    public GameObject pausePanel;
    public Movement playerMovement;
    public GameObject winPanel;
    public GameObject losePanel;
    public GamePlay gamePlay;

    public void AgainButton()
    {
        gamePlay.backGroundMusic.PlaySound(gamePlay.backGroundMusic.button);
        losePanel.SetActive(false);
        winPanel.SetActive(false);
        gamePlay.PlayAgain();
    }
    

    public void CutButton()
    {
        playerMovement.PlayerCut();
    }
    

    public void NoButton()
    {
        gamePlay.backGroundMusic.PlaySound(gamePlay.backGroundMusic.button);
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }

    public void YesButton()
    {
        StartCoroutine(YesButtonAnim());
    }

    private IEnumerator YesButtonAnim()
    {
        Time.timeScale = 1;
        gamePlay.backGroundMusic.PlaySound(gamePlay.backGroundMusic.button);
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(0);
    }
    
    public void PauseButton()
    {
        gamePlay.backGroundMusic.PlaySound(gamePlay.backGroundMusic.button);
        pausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    private void Start()
    {
        pausePanel.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        Time.timeScale = 1;
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
    }
}
