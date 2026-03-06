using UnityEngine;
using UnityEngine.UI;
using TMPro;  // 导入 TextMeshPro 命名空间

public class SaveLoad : MonoBehaviour
{
    [Header("Save Buttons")]
    public Button[] saveButtons;  // 用于存档的按钮（最多 3 个）

    [Header("Game Time UI")]
    public TextMeshProUGUI[] buttonLabels;  // 用于显示每个按钮标签的 TextMeshPro UI 文本

    [Header("Timespan(min) for One Day")]
    public float minPerDay = 5;  // 游戏内每一天的分钟数（时间流速）

    private int date = 1;  // 游戏日期
    private bool isPaused = false;  // 游戏是否暂停

    private const string TIME_SPEED_KEY = "TimeSpeed";  // 存档流速的键
    private const string DATE_KEY = "GameDate";  // 存档日期的键
    private const string PAUSE_KEY = "GamePaused";  // 存档暂停状态的键

    private Clock clock;  // 引用 Clock 脚本

    void Start()
    {
        // 获取 Clock 脚本的引用
        clock = FindObjectOfType<Clock>();

        // 初始化存档按钮
        for (int i = 0; i < saveButtons.Length; i++)
        {
            int index = i;  // 获取按钮索引
            saveButtons[i].onClick.AddListener(() => SaveGame(index));  // 绑定存档事件
            LoadSaveButtonText(index);  // 加载按钮的文字（显示日期或空）
        }

        // 初始化日期UI
        if (buttonLabels.Length > 0)
        {
            buttonLabels[0].text = "Day " + clock.GetDate();
        }
    }

    // 存档
    void SaveGame(int saveSlot)
    {
        // 获取当前日期
        date = clock.GetDate();

        // 保存存档数据
        PlayerPrefs.SetInt("SaveDate" + saveSlot, date);
        PlayerPrefs.SetFloat("SaveTimeSpeed" + saveSlot, minPerDay);
        PlayerPrefs.SetInt("SavePaused" + saveSlot, isPaused ? 1 : 0);
        PlayerPrefs.Save();

        LoadSaveButtonText(saveSlot);  // 存档后更新按钮文字
        Debug.Log("Game saved to slot " + saveSlot);
    }

    // 加载存档按钮的文字
    void LoadSaveButtonText(int saveSlot)
    {
        // 从 PlayerPrefs 中获取存档的日期（默认为 -1）
        int savedDate = PlayerPrefs.GetInt("SaveDate" + saveSlot, -1);

        // 获取当前按钮对应的 TextMeshProUGUI
        TextMeshProUGUI buttonText = buttonLabels[saveSlot];

        if (savedDate == -1)
        {
            buttonText.text = "空";  // 如果没有存档，显示“空”
        }
        else
        {
            buttonText.text = "Day " + savedDate;  // 显示存档的日期
        }
    }
}