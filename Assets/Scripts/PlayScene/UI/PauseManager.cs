using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class PauseManager : MonoBehaviour
{
    // Referencias al panel de pausa
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject continueButton;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject backToMenuButton;
    [SerializeField] private GameObject backPanel;
    [SerializeField] private GameObject exitGameButton;
    [SerializeField] private GameObject exitPanel;

    // Referencias ajenas
    [SerializeField] private SettingsChanger settingsChanger;
    [SerializeField] private StarterAssetsInputs starterAssetsInputs;
    [SerializeField] private FirstPersonController firstPersonController;
    [SerializeField] private NarratorManager narratorManager;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    // Variable para garantizar que todo funciona correctamente
    private bool isPaused = false;

    private void Start()
    {
        starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>();
        firstPersonController = FindFirstObjectByType<FirstPersonController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            EnterPauseFromGameplay();
        }

        if (isPaused)
        {
            firstPersonController.RotationSpeed = 0;
        }
    }

    void RestartAllPrefabs()
    {
        backPanel.SetActive(false);
        exitPanel.SetActive(false);
        settingsMenu.SetActive(false);
        pauseMenu.SetActive(false);
    }

    // Funciones para el menú de pausa
    public void EnterPauseFromGameplay()
    {
        if (!isPaused)
        {            
            Time.timeScale = 0;
            isPaused = true;
            starterAssetsInputs.cursorInputForLook = false;
            starterAssetsInputs.cursorLocked = false;            
            firstPersonController.RotationSpeed = 0;
            pauseMenu.SetActive(true);
            narratorManager.PauseNarrator();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }        
    }

    public void ExitPause()
    {
        isPaused = false;
        RestartAllPrefabs();
        Time.timeScale = 1;
        starterAssetsInputs.cursorInputForLook = true;
        starterAssetsInputs.cursorLocked = true;
        firstPersonController.RotationSpeed = Data.cameraSens;
        narratorManager.ResumeNarrator();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void BackToMenu()
    {
        RestartAllPrefabs();
        backPanel.SetActive(true);
    }

    public void ExitMenu()
    {
        RestartAllPrefabs();
        exitPanel.SetActive(true);
    }

    public void PauseDefault()
    {
        RestartAllPrefabs();
        pauseMenu.SetActive(true);
    }

    public void ChangeToSettings()
    {
        RestartAllPrefabs();
        settingsMenu.SetActive(true);
        settingsChanger.ChangeToGeneral();
    }

    public void ChangeToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}