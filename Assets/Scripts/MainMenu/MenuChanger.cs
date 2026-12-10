using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuChanger : MonoBehaviour
{
    // Script que haría de patrón State

    // Referencias a los prefabs del menú
    [SerializeField] private GameObject mainMenuPrefab;
    [SerializeField] private GameObject creditsPrefab;
    [SerializeField] private GameObject settingsPrefab;    
    [SerializeField] private GameObject notesPrefab;
    [SerializeField] private GameObject exitPanelPrefab;

    [SerializeField] private SettingsChanger settingsChanger;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Función para cambiar de escena
    public void ChangeToGameScene()
    {
        SceneManager.LoadScene("PlayGround"); 
    }


    // Funciones para que cambie el menú
   void RestartAllPrefabs()
    {
        mainMenuPrefab.SetActive(false);
        creditsPrefab.SetActive(false);
        settingsPrefab.SetActive(false);
        notesPrefab.SetActive(false);
        exitPanelPrefab.SetActive(false);        
    }   

    public void ChangeToMainMenu()
    {
        RestartAllPrefabs();
        mainMenuPrefab.SetActive(true);
    }

    public void ChangeToCredits()
    {
        RestartAllPrefabs();
        creditsPrefab.SetActive(true);       
    }

    public void ChangeToSettings()
    {
        RestartAllPrefabs();
        settingsPrefab.SetActive(true);
        settingsChanger.ChangeToGeneral();
    }

    public void ChangeToNotes()
    {
        RestartAllPrefabs();
        notesPrefab.SetActive(true);
    }

    public void ShowExitPanel()
    {
        RestartAllPrefabs();
        exitPanelPrefab.SetActive(true);
    }    
}
