using System;
using UnityEngine;

[Serializable]
public class SettingsData
{
    /* TODOS LOS TOGGLES SERÁN BOOL
     * TODOS LOS SLIDERS SERÁN FLOAT
     * TODOS LOS DROPDOWNS SERÁN INT     
     */

    // VARIABLES POR DEFECTO
    public const bool def_hints = true;
    public const bool def_notifications = true;
    public const bool def_visualPreset = false;
    public const bool def_audioPreset = false;
    public const int def_daltonism = 0; // No
    public const bool def_highContrast = false;
    public const int def_fontSize = 1; // Mediano
    public const bool def_motionBlur = true;
    public const float def_cameraSens = 1f;
    public const float def_fov = 40; 
    public const float def_masterVolume = 0.7f; // Comienza en 0.7 para que la música al inicio no duela en caso de estar muy alta
    public const float def_musicVolume = 0.7f;
    public const float def_sfxVolume = 0.7f;
    public const float def_narratorVolume = 0.7f;
    public const bool def_subtitles = false;
    public const bool def_highPitch = true;
    public const int def_interactionType = 0; // Tocar 
    public const bool def_dpad = false;

    // Variables generales
    public bool hints;
    public bool notifications;
    public bool visualPreset; // Este preset quita el motionBlur, pone el High Contrast y cambia el font size a Grande. Al desactivar, estas opciones vuelven a su estado por defecto.
    public bool audioPreset; // Este preset activa los subtítulos y desactiva los sonidos agudos. Al desactivar, revierte estas opciones.
    public string language; // "es" para Español y "en" para Inglés

    // Variables visuales
    public int daltonism; // 0 = NO; 1 = DEUTERANOPIA; 2 = TRITANOPIA; 3 = PROTANOPIA
    public bool highContrast;
    public int fontSize; // 0 = PEQUEÑO, 1 = MEDIANO, 2 = GRANDE
    public bool motionBlur;
    public float cameraSens; // El valor se multiplica por RotationSpeed en FirstPersonController (StarterAssets). Conviene no dejarlo nunca en menos de 0.3 y que no aumente de 2.5 el resultado de esta multiplicación para evitar giros muy lentos o mareos.
    public float fov; // El FOV podrá cambiar entre 30 y 100 y se aplica directamente en Cinemachine.

    // Variables de audio
    public float masterVolume;
    public float musicVolume;
    public float narratorVolume;
    public float sfxVolume;
    public bool subtitles;
    public bool highPitch;

    // Variables de controles
    public int interactionType; // 0 = TOCAR, 1 = MANTENER
    public bool dpad;

    // Constructor. Asigna todos los valores por defecto
    public SettingsData()
    {
        ResetAll();
    }

    private void ResetGeneral()
    {
        hints = def_hints;
        notifications = def_notifications;
        visualPreset = def_visualPreset;
        audioPreset = def_audioPreset;
    }

    private void ResetVisual()
    {
        daltonism = def_daltonism;
        highContrast = def_highContrast;
        fontSize = def_fontSize;
        motionBlur = def_motionBlur;
        cameraSens = def_cameraSens;
        fov = def_fov;
        visualPreset = def_visualPreset;
    }

    private void ResetAudio()
    {
        masterVolume = def_masterVolume;
        musicVolume = def_musicVolume;
        sfxVolume = def_sfxVolume;
        narratorVolume = def_narratorVolume;
        subtitles = def_subtitles;
        highPitch = def_highPitch;
        audioPreset = def_audioPreset;
    }

    private void ResetControls()
    {
        interactionType = def_interactionType;
        dpad = def_dpad;
    }

    public void ResetAll()
    {        
        ResetAudio();
        ResetGeneral();
        ResetVisual();
        ResetControls();
    }

    public void SetVisualPreset(bool toggle)
    {
        visualPreset = toggle;

        if(visualPreset)
        {
            highContrast = true;
            fontSize = 2;
            motionBlur = false;
        }
        else
        {
            highContrast = def_highContrast;
            fontSize = def_fontSize;
            motionBlur = def_motionBlur;
        }
        
    }

    public void SetAudioPreset(bool toggle)
    {
        audioPreset = toggle;

        if (audioPreset)
        {
            subtitles = true;
            highPitch = false;
        }
        else
        {
            subtitles = def_subtitles;
            highPitch = def_highPitch;
        }

    }
}
