using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    //click sound
    // Load Main Gameplay

    public void Main()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Load Main Gameplay
    public void Play()
    {
        SceneManager.LoadScene("GameScene");
    }

    // Load Main Gameplay
    public void Intro()
    {
        SceneManager.LoadScene("IntroScene");
    }

    // Load Main Gameplay
    public void Credits()
    {
        SceneManager.LoadScene("CreditScene");
    }

    //Ends Program
    public void Quit()
    {
        
        Application.Quit();
        Debug.Log("Quiting Game");
    }
}
