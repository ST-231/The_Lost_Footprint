using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour
{
    public GameObject panel; // UI 面板
    public Button button1;   // 按钮1
    public Button button2;   // 按钮2
    public Button button3;   // 按钮3
    public Button button4;   // 按钮4
    public Button button5;   // 按钮5
    public TMP_Text textMeshPro; // 用于显示的文字

    public Button buttonA;   // 按钮A
    public Button buttonB;   // 按钮B
    public Button buttonC;   // 按钮C
    public Button buttonD;   // 按钮D

    private bool isPaused = false; // 游戏是否暂停

    void Start()
    {
        // 初始化面板和文字
        panel.SetActive(false);
        textMeshPro.gameObject.SetActive(false);
        button5.gameObject.SetActive(false); // 初始时隐藏按钮5

        buttonA.gameObject.SetActive(false); // 初始时隐藏按钮A
        buttonB.gameObject.SetActive(false); // 初始时隐藏按钮B
        buttonC.gameObject.SetActive(false); // 初始时隐藏按钮C
        buttonD.gameObject.SetActive(false); // 初始时隐藏按钮D

        // 为按钮绑定功能
        button1.onClick.AddListener(ResumeGame);
        button2.onClick.AddListener(ReturnToMainScene);
        button3.onClick.AddListener(ShowABCDBtns); // 按钮3显示A、B、C、D
        button4.onClick.AddListener(HideButtonsShowText);
        button5.onClick.AddListener(ToggleButtonsAndText); // 绑定按钮5的点击事件

        buttonD.onClick.AddListener(HideABCDShow1234); // 按钮D隐藏A、B、C、D并显示按钮1-4

        // 给 panel 添加点击事件
        Button panelButton = panel.GetComponent<Button>();
        if (panelButton != null)
        {
            panelButton.onClick.AddListener(ShowButtonsAndHideText);
        }
        else
        {
            Debug.LogWarning("No Button component found on panel. Please add one to the panel.");
        }
    }

    void Update()
    {
        // 监听 ESC 键，召唤出面板
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // 切换暂停状态
    void TogglePause()
    {
        isPaused = !isPaused;
        panel.SetActive(isPaused);

        if (isPaused)
        {
            Time.timeScale = 0f; // 暂停游戏
        }
        else
        {
            Time.timeScale = 1f; // 恢复游戏
        }
    }

    // 恢复游戏并隐藏面板
    void ResumeGame()
    {
        isPaused = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    // 返回索引为0的场景
    void ReturnToMainScene()
    {
        Time.timeScale = 1f; // 确保游戏时间恢复正常
        SceneManager.LoadScene(0);
    }

    // 显示 A、B、C、D 按钮
    void ShowABCDBtns()
    {
        button1.gameObject.SetActive(false);
        button2.gameObject.SetActive(false);
        button3.gameObject.SetActive(false);
        button4.gameObject.SetActive(false);

        buttonA.gameObject.SetActive(true);
        buttonB.gameObject.SetActive(true);
        buttonC.gameObject.SetActive(true);
        buttonD.gameObject.SetActive(true);
    }

    // 隐藏 A、B、C、D 按钮，显示 1、2、3、4 按钮
    void HideABCDShow1234()
    {
        buttonA.gameObject.SetActive(false);
        buttonB.gameObject.SetActive(false);
        buttonC.gameObject.SetActive(false);
        buttonD.gameObject.SetActive(false);

        button1.gameObject.SetActive(true);
        button2.gameObject.SetActive(true);
        button3.gameObject.SetActive(true);
        button4.gameObject.SetActive(true);
    }

    // 隐藏所有按钮并显示文字
    void HideButtonsShowText()
    {
        button1.gameObject.SetActive(false);
        button2.gameObject.SetActive(false);
        button3.gameObject.SetActive(false);
        button4.gameObject.SetActive(false);
        button5.gameObject.SetActive(true); // 显示按钮5
        textMeshPro.gameObject.SetActive(true); // 显示文字
    }

    // 点击 panel 区域后，隐藏文字并显示按钮
    void ShowButtonsAndHideText()
    {
        button1.gameObject.SetActive(true);
        button2.gameObject.SetActive(true);
        button3.gameObject.SetActive(true);
        button4.gameObject.SetActive(true);
        button5.gameObject.SetActive(false); // 隐藏按钮5
        textMeshPro.gameObject.SetActive(false); // 隐藏文字
    }

    // 切换按钮和文字的显示状态
    void ToggleButtonsAndText()
    {
        bool isTextActive = textMeshPro.gameObject.activeSelf;

        // 如果文字显示，隐藏文字和按钮5，显示其他按钮
        if (isTextActive)
        {
            textMeshPro.gameObject.SetActive(false); // 隐藏文字
            button5.gameObject.SetActive(false);    // 隐藏按钮5

            button1.gameObject.SetActive(true);
            button2.gameObject.SetActive(true);
            button3.gameObject.SetActive(true);
            button4.gameObject.SetActive(true);
        }
        else
        {
            // 如果文字隐藏，显示文字和按钮5，隐藏其他按钮
            textMeshPro.gameObject.SetActive(true); // 显示文字
            button5.gameObject.SetActive(true);     // 显示按钮5

            button1.gameObject.SetActive(false);
            button2.gameObject.SetActive(false);
            button3.gameObject.SetActive(false);
            button4.gameObject.SetActive(false);
        }
    }
}