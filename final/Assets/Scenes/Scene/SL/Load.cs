using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    [Header("Load Buttons")]
    public Button[] loadButtons;  // 用于读档的按钮（最多 3 个）

    [Header("Game Time UI")]
    public TextMeshProUGUI[] buttonLabels;  // 用于显示按钮标签的 TextMeshPro UI 文本
    public TextMeshProUGUI dateUI;  // 用于显示当前日期的 TextMeshPro UI 文本

    private const string TIME_SPEED_KEY = "TimeSpeed";  // 存档流速的键
    private const string DATE_KEY = "GameDate";  // 存档日期的键
    private const string PAUSE_KEY = "GamePaused";  // 存档暂停状态的键

    void Start()
    {
        // 初始化读档按钮
        for (int i = 0; i < loadButtons.Length; i++)
        {
            int index = i;  // 获取按钮索引
            loadButtons[i].onClick.AddListener(() => LoadGameState(index));  // 绑定读档事件
            UpdateButtonLabel(index);  // 更新按钮标签
        }
    }

    // 读取存档
    void LoadGameState(int saveSlot)
    {
        int savedDate = PlayerPrefs.GetInt("SaveDate" + saveSlot, -1);  // 获取存档日期（如果没有存档，返回 -1）
        if (savedDate == -1)
        {
            Debug.Log("No saved game in slot " + saveSlot);
            return;  // 如果没有存档，则不加载
        }

        // 从存档中加载游戏数据
        float savedTimeSpeed = PlayerPrefs.GetFloat("SaveTimeSpeed" + saveSlot, 5f);
        int savedPause = PlayerPrefs.GetInt("SavePaused" + saveSlot, 0);

        // 设定游戏数据
        Clock clock = FindObjectOfType<Clock>();
        if (clock != null)
        {
            // 设置日期
            clock.SetDate(savedDate);  // 设置为存档的日期
            // 设置暂停状态
            clock.SetPaused(savedPause == 1);  // 如果存档状态是暂停，则设置暂停状态
        }

        // 更新 UI
        if (dateUI)
        {
            dateUI.text = "Day " + savedDate;
        }

        Debug.Log("Game loaded from slot " + saveSlot);

        // 存储加载的状态，以便 Scene2GameManager 可以恢复
        PlayerPrefs.SetInt("SaveDate", savedDate);
        PlayerPrefs.SetFloat("SaveTimeSpeed", savedTimeSpeed);
        PlayerPrefs.SetInt("SavePaused", savedPause);
        PlayerPrefs.Save();

        // 跳转到场景 "Scene"
        SceneManager.LoadScene("Scene");  // 加载场景 "Scene"
    }

    // 更新按钮标签（显示存档的日期或"空"）
    void UpdateButtonLabel(int saveSlot)
    {
        int savedDate = PlayerPrefs.GetInt("SaveDate" + saveSlot, -1);  // 获取存档日期
        if (savedDate == -1)
        {
            buttonLabels[saveSlot].text = "空";  // 如果没有存档，显示“空”
        }
        else
        {
            buttonLabels[saveSlot].text = "Day " + savedDate;  // 显示存档中的日期
        }
    }
}