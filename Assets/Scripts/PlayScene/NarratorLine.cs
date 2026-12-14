using UnityEngine;
using UnityEngine.Localization;

public class NarratorLine : MonoBehaviour
{
    [SerializeField] private NarratorManager narratorManager;
    [SerializeField] private LocalizedString line;
    
    [ContextMenu("Play")]
    public void Play()
    {
        narratorManager.Play(line);
    }
}