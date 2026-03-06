using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    public GameObject panel1; // 面板1
    public GameObject panel2; // 面板2

    void Start()
    {
        // 初始化面板为隐藏状态
        panel1.SetActive(false);
        panel2.SetActive(false);
    }

    // 加载指定的场景
    public void SwitchScene()
    {
        SceneManager.LoadScene(1); // 加载场景1
    }

    // 退出游戏
    public void ExitGame()
    {
        Debug.Log("Exiting game...");
        Application.Quit();

        // 编辑器中测试可以使用以下代码来模拟退出游戏
        // UnityEditor.EditorApplication.isPlaying = false;
    }

    // 显示面板1，隐藏其他面板
    public void ShowPanel1()
    {
        panel1.SetActive(true);
        panel2.SetActive(false);
    }

    // 显示面板2，隐藏其他面板
    public void ShowPanel2()
    {
        panel1.SetActive(false);
        panel2.SetActive(true);
    }

    // 隐藏指定面板
    public void HidePanel(GameObject panel)
    {
        panel.SetActive(false);
    }
}