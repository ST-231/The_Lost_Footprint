using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeSpeedController : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider timeSpeedSlider;          // 滑动条
    public TextMeshProUGUI timeSpeedText;   // 用于显示流速的文本

    [Header("Default Time Speed Settings")]
    public float defaultTimeSpeed = 5f;     // 默认时间流速（Min Per Day）

    private const string TIME_SPEED_KEY = "TimeSpeed"; // 用于存储流速的 PlayerPrefs 键

    void Start()
    {
        // 初始化滑动条和文本
        float savedSpeed = PlayerPrefs.GetFloat(TIME_SPEED_KEY, defaultTimeSpeed);
        timeSpeedSlider.value = savedSpeed; // 设置滑动条初始值
        UpdateTimeSpeedText(savedSpeed);    // 更新显示的流速值

        // 监听滑动条值变化
        timeSpeedSlider.onValueChanged.AddListener(OnTimeSpeedChanged);
    }

    // 滑动条值变化时调用
    private void OnTimeSpeedChanged(float value)
    {
        PlayerPrefs.SetFloat(TIME_SPEED_KEY, value); // 保存流速设置
        PlayerPrefs.Save();                          // 强制保存
        UpdateTimeSpeedText(value);                 // 更新文本
    }

    // 更新文本显示
    private void UpdateTimeSpeedText(float value)
    {
        if (timeSpeedText != null)
        {
            timeSpeedText.text = $"流速: {value:F1} 分钟/天"; // 格式化显示 1 位小数
        }
    }
}