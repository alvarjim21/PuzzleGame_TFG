using System.Collections;
using UnityEngine;
using UnityEngine.Localization;

public class SFXSubtitleManager : MonoBehaviour
{
    [SerializeField] private GameObject subtitlePrefab;
    [SerializeField] private Transform subtitleContainer;

    [SerializeField] private float subtitleDuration = 3f;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    public void ShowSubtitle(LocalizedString line)
    {
        // No lanza el subtítulo si no está activado
        if (!Data.subtitles) return;

        StartCoroutine(ShowSubtitleCoroutine(line));
    }

    private IEnumerator ShowSubtitleCoroutine(LocalizedString line)
    {
        GameObject subtitle = Instantiate(subtitlePrefab, subtitleContainer);

        SFXSubtitle sfxSubtitle = subtitle.GetComponent<SFXSubtitle>();

        sfxSubtitle.SetLine(line);

        yield return new WaitForSeconds(subtitleDuration);

        Destroy(subtitle);
    }
}