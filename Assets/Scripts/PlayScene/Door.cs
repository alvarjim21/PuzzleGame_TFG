using UnityEngine;
using UnityEngine.Localization;

public class Door : MonoBehaviour
{
    // Referencia a la entrada de la puerta
    [SerializeField] private GameObject entrance;

    // Sonidos de activación y desactivación
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clipActivated;
    [SerializeField] private AudioClip clipDeactivated;

    // Subtitulos de los sonidos
    private SFXSubtitleManager sfxManager;
    [SerializeField] private LocalizedString activatedSubtitle;
    [SerializeField] private LocalizedString deactivatedSubtitle;


    // Estado de la puerta
    public bool isOpen {  get; private set; }

    private void Awake()
    {
        isOpen = false;
        entrance.SetActive(true);
    }

    private void Start()
    {
        sfxManager = FindFirstObjectByType<SFXSubtitleManager>();
    }

    public void Open()
    {
        if (isOpen)
            return;

        Debug.Log("Door.Open() ejecutado");        

        Debug.Log("Desactivando: " + entrance.name);

        entrance.SetActive(false);
        source.clip = clipActivated;
        source.Play();
        if (sfxManager != null) sfxManager.ShowSubtitle(activatedSubtitle);
        isOpen = true;
    }

    public void Close()
    {
        if (!isOpen)
            return;

        Debug.Log("Door.Close() ejecutado");

        Debug.Log("Activando: " + entrance.name);

        entrance.SetActive(true);
        source.clip = clipDeactivated;
        source.Play();
        if (sfxManager != null) sfxManager.ShowSubtitle(deactivatedSubtitle);
        isOpen = false;
    }
}
