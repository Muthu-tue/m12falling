using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class GameController : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    public Canvas GameOverCanvas;
    public TMP_Text TimerText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Time.timeScale = 1f; // un-freeze after a Retry

        if (playerController !=null){
            playerController.PlayerDied+=WhenPlayerDies;
        }
        if (GameOverCanvas.gameObject.activeSelf)
        {
            GameOverCanvas.gameObject.SetActive(false);
        }
    }
    void WhenPlayerDies()
    {
        // Freeze everything so the ball stays stuck on the player, visible, under the
        // Game Over screen. UI buttons still work while time is frozen.
        Time.timeScale = 0f;
        GameOverCanvas.gameObject.SetActive(true);
        TimerText.text="You Laster:"+ Math.Round(Time.timeSinceLevelLoad,2);
        if (playerController !=null){
            playerController.PlayerDied-=WhenPlayerDies;
        } 
    }
   public void RetryClicked()
   {
    Time.timeScale = 1f;
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
   }
}
