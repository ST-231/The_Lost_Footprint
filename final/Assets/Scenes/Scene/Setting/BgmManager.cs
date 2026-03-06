using UnityEngine;

public class BGMManager : MonoBehaviour
{
    [Header("Audio Source for BGM")]
    public AudioSource bgmAudioSource; // ≥°æ∞µƒ±≥æ∞“Ù¿÷“Ù∆µ‘¥

    void Start()
    {
        // ¥” PlayerPrefs º”‘ÿ“Ù¡ø…Ë÷√
        float savedVolume = PlayerPrefs.GetFloat("BGMVolume", 1.0f);
        bgmAudioSource.volume = savedVolume; // …Ë÷√±≥æ∞“Ù¿÷“Ù¡ø
    }
}