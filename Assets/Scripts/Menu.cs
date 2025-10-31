
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject pausePanel; 

    private bool _isGamePaused = false; 

  
    void Start()
    {
       
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        _isGamePaused = false;
        
        SetNormalTimeScale(); 
    }


    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            
            TogglePauseMenu(); 
        }
    }

    
    public void LoadNextLevel()
    {
        
        LoadSceneByBuildIndex(3);
    }

   
    public void StartGame()
    {
        LoadSceneByBuildIndex(2);
    }

    
    public void QuitGame()
    {
        Debug.Log("Exiting application...");
        Application.Quit();
    }

    
    public void LoadMainMenu()
    {
        LoadSceneByBuildIndex(0);
    }

   
    public void RestartLevel()
    {
        
        LoadSceneByBuildIndex(SceneManager.GetActiveScene().buildIndex);
    }

    
    public void LoadTutorial()
    {
        LoadSceneByBuildIndex(1);
    }

    
    public void ResumeGame()
    {
        
        SetPauseStatus(false); 
    }

    
    public void PauseGame()
    {
        
        SetPauseStatus(true); 
    }


    private void LoadSceneByBuildIndex(int buildIndex)
    {
        SetNormalTimeScale();
        SceneManager.LoadScene(buildIndex);
    }

    
    private void SetNormalTimeScale()
    {
        Time.timeScale = 1f;
    }

    
    private void TogglePauseMenu()
    {
       
        SetPauseStatus(!_isGamePaused);
    }

    
    private void SetPauseStatus(bool shouldPause)
    {
        _isGamePaused = shouldPause;

        if (pausePanel != null)
        {
            pausePanel.SetActive(_isGamePaused);
        }

        if (_isGamePaused)
        {
          
            Time.timeScale = 0f;
        }
        else
        {
            SetNormalTimeScale();
        }
    }
}