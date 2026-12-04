using UnityEngine;

public class SettingsChanger : MonoBehaviour
{
    [SerializeField] private GameObject generalPrefab;
    [SerializeField] private GameObject visual1Prefab;
    [SerializeField] private GameObject visual2Prefab;
    [SerializeField] private GameObject audio1Prefab;
    [SerializeField] private GameObject audio2Prefab;
    [SerializeField] private GameObject controlPrefab;

    void RestartAllSettingsPrefabs()
    {
        generalPrefab.SetActive(false);
        visual1Prefab.SetActive(false);
        visual2Prefab.SetActive(false);
        audio1Prefab.SetActive(false);
        audio2Prefab.SetActive(false);
        controlPrefab.SetActive(false);
    }

    public void ChangeToGeneral()
    {
        RestartAllSettingsPrefabs();
        generalPrefab.SetActive(true);
    }

    public void ChangeToVisual1()
    {
        RestartAllSettingsPrefabs();
        visual1Prefab.SetActive(true);
    }

    public void ChangeToVisual2()
    {
        RestartAllSettingsPrefabs();
        visual2Prefab.SetActive(true);
    }

    public void ChangeToAudio1()
    {
        RestartAllSettingsPrefabs();
        audio1Prefab.SetActive(true);
    }

    public void ChangeToAudio2()
    {
        RestartAllSettingsPrefabs();
        audio2Prefab.SetActive(true);
    }

    public void ChangeToControl()
    {
        RestartAllSettingsPrefabs();
        controlPrefab.SetActive(true);
    }
}
