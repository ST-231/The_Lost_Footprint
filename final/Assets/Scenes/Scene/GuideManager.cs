using UnityEngine;
using UnityEngine.UI;  // 或者使用 TMPro，如果你使用TextMeshPro
using System.Collections;

public class GuideManager : MonoBehaviour
{
    public GameObject[] guidePanels;  // 用于存储各个引导面板
    public float delayBetweenSteps = 2f;  // 每一步之间的延迟时间

    private int currentStep = 0;

    void Start()
    {
        // 初始时所有的引导面板隐藏
        foreach (GameObject panel in guidePanels)
        {
            panel.SetActive(false);
        }

        // 开始显示引导
        StartCoroutine(ShowGuide());
    }

    // 启动引导流程
    IEnumerator ShowGuide()
    {
        foreach (GameObject panel in guidePanels)
        {
            panel.SetActive(true);  // 显示当前的引导面板
            yield return new WaitForSeconds(delayBetweenSteps);  // 等待指定时间
            panel.SetActive(false);  // 隐藏当前引导面板
        }

        // 引导完成
        Debug.Log("Guide finished!");
    }
}