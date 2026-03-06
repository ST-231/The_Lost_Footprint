using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [Header("Volume Slider")]
    public Slider volumeSlider; // 滑动条组件

    [Header("Test Audio")]
    public AudioSource testAudioSource; // 测试音效音频源

    void Start()
    {
        // 从 PlayerPrefs 加载音量设置（默认值为 1.0f）
        float savedVolume = PlayerPrefs.GetFloat("BGMVolume", 1.0f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        // 监听滑动条值的变化
        volumeSlider.onValueChanged.AddListener(SetVolume);

        // 设置测试音效的初始音量
        if (testAudioSource != null)
        {
            testAudioSource.volume = savedVolume;
        }
    }

    // 设置音量并实时反馈
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume; // 设置全局音量
        PlayerPrefs.SetFloat("BGMVolume", volume); // 保存音量设置
        PlayerPrefs.Save(); // 强制保存

        // 实时调整测试音效音量
        if (testAudioSource != null)
        {
            testAudioSource.volume = volume;

            // 如果测试音效未播放，开始播放循环测试音效
            if (!testAudioSource.isPlaying)
            {
                testAudioSource.Play();
            }
        }
    }
}