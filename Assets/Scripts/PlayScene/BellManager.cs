using UnityEngine;
using UnityEngine.Localization;

public class BellManager : MonoBehaviour
{
    // Referencia al AudioSource de las campanas
    private AudioSource bellSource;

    // Subtitulos de los sonidos
    private SFXSubtitleManager sfxManager;
    [SerializeField] private LocalizedString activatedSubtitle;

    // Tiempo entre campanadas
    [SerializeField] private float bellInterval = 10.0f;

    private void Awake()
    {
        bellSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        sfxManager = FindFirstObjectByType<SFXSubtitleManager>();
    }

    public void StartBells()
    {
        CancelInvoke(nameof(PlayBell));

        InvokeRepeating(nameof(PlayBell), 0.0f, bellInterval);
    }

    public void StopBells()
    {
        CancelInvoke(nameof(PlayBell));

        if (bellSource != null)
        {
            bellSource.Stop();
        }
    }

    private void PlayBell()
    {
        if (bellSource == null) return;

        bellSource.Play();
        sfxManager.ShowSubtitle(activatedSubtitle);
    }

    private void OnDisable()
    {
        StopBells();
    }
}