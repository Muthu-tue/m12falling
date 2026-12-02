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
        GameOverCanvas.gameObject.SetActive(true);
        TimerText.text="You Laster:"+ Math.Round(Time.timeSinceLevelLoad,2);
        if (playerController !=null){
            playerController.PlayerDied-=WhenPlayerDies;
        } 
    }
   public void RetryClicked()
   {
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
   }
}
