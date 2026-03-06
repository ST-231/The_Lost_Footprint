using System;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
    [Header("Date and Time UI")]
    public Text dateUI; // 用于显示日期的 UI 文本

    [Header("Timespan(min) for One Day")]
    public float minPerDay = 5; // 1 天对应的实际时间（以分钟计）
    private int date = 1;       // 游戏日期，从第 1 天开始

    [Header("Skybox")]
    public GameObject sky; // 天空盒对象
    private Vector3 skydegree;

    [Header("Transform Setting")]
    public Transform hoursTransform;   // 时针
    public Transform minutesTransform; // 分针
    public Transform secondsTransform; // 秒针

    private float degreesPerHour;
    private float degreesPerMinute;
    private float degreesPerSecond;

    private double gameTimeInMinutes = 0; // 游戏内累计时间（以分钟计）
    private bool isPaused = false;        // 游戏是否暂停
    private float lastUpdateTime = 0f;    // 上一次更新的真实时间

    private const string TIME_SPEED_KEY = "TimeSpeed"; // 时间流速保存键
    private const string DATE_KEY = "GameDate"; // 游戏日期保存键
    private const string PAUSE_KEY = "GamePaused"; // 游戏暂停状态保存键


    // 获取和设置日期
    public int GetDate() => date;
    public void SetDate(int newDate)
    {
        date = newDate;
        PlayerPrefs.SetInt(DATE_KEY, date);
        PlayerPrefs.Save();
    }

    // 获取和设置暂停状态
    public bool IsPaused() => isPaused;
    public void SetPaused(bool paused)
    {
        isPaused = paused;
        PlayerPrefs.SetInt(PAUSE_KEY, isPaused ? 1 : 0);
        PlayerPrefs.Save();
    }

    void Start()
    {
        // 初始化时间流速
        degreesPerHour = 360f / 24;   // 1 小时 = 15 度
        degreesPerMinute = 360f / 60; // 1 分钟 = 6 度
        degreesPerSecond = 360f / 60; // 1 秒 = 6 度

        // 从 PlayerPrefs 中读取游戏日期（默认值为 1）
        date = PlayerPrefs.GetInt(DATE_KEY, 1);

        // 从 PlayerPrefs 中读取游戏暂停状态（默认为不暂停）
        isPaused = PlayerPrefs.GetInt(PAUSE_KEY, 0) == 1;

        // 从 PlayerPrefs 获取时间流速
        minPerDay = PlayerPrefs.GetFloat(TIME_SPEED_KEY, 5f);

        // 初始化界面
        if (dateUI)
        {
            dateUI.text = "Day " + date;
        }

        lastUpdateTime = Time.time; // 初始化真实时间记录
    }

    void Update()
    {
        // 按下 ESC 键暂停或恢复游戏
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (!isPaused)
        {
            UpdateGameTime();  // 只有在未暂停时才更新游戏时间
        }

        // 更新天空盒的旋转
        if (sky)
        {
            sky.transform.rotation = Quaternion.Euler(skydegree);
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        lastUpdateTime = Time.time; // 重置暂停时的时间记录
        PlayerPrefs.SetInt(PAUSE_KEY, isPaused ? 1 : 0); // 保存暂停状态到 PlayerPrefs
        PlayerPrefs.Save(); // 保存数据
    }

    void UpdateGameTime()
    {
        // 根据真实时间计算游戏内时间推进
        float currentTime = Time.time;
        float deltaTime = currentTime - lastUpdateTime; // 计算两帧之间的真实时间
        lastUpdateTime = currentTime;

        // 真实时间转化为游戏内时间
        gameTimeInMinutes += (deltaTime / 60f) * (24 * 60 / minPerDay);

        // 计算游戏内当前总小时数
        double gameHours = gameTimeInMinutes / 60.0;

        // 更新日期
        int newDate = 1 + (int)(gameHours / 24);
        if (newDate != date)
        {
            date = newDate;
            if (dateUI)
            {
                dateUI.text = "Day " + date;
            }

            // 保存日期到 PlayerPrefs
            PlayerPrefs.SetInt(DATE_KEY, date);
            PlayerPrefs.Save(); // 保存数据
        }

        // 更新时针、分针、秒针的旋转
        double hoursInCurrentDay = gameHours % 24;
        hoursTransform.localRotation = Quaternion.Euler(0f, -(float)(hoursInCurrentDay * degreesPerHour), 0f);

        double minutesInCurrentHour = (gameTimeInMinutes % 60);
        minutesTransform.localRotation = Quaternion.Euler(0f, -(float)(minutesInCurrentHour * degreesPerMinute), 0f);

        double secondsInCurrentMinute = (gameTimeInMinutes * 60) % 60;
        secondsTransform.localRotation = Quaternion.Euler(0f, -(float)(secondsInCurrentMinute * degreesPerSecond), 0f);

        // 更新天空盒旋转
        skydegree.x = ((float)(hoursInCurrentDay * degreesPerHour)) % 360;
    }
}