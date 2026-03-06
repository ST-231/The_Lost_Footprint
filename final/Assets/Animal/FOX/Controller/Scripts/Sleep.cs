using Fox.Controller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Sleep : MonoBehaviour
{
    [Header("睡觉相关设置")]
    public float sleepRange = 5f; // 检测范围
    public Image screenOverlay;   // 用于屏幕变暗的UI图像
    public float darkSpeed = 1f;  // 屏幕变暗速度
    public float sleepTime = 5f;  // 睡觉时间
    private bool isSleeping = false;
    private float originalHealth;
    private float originalHunger;

    private PlayerController playerController; // 玩家控制器
    private PlayerValue playerValue;           // 玩家健康与饥饿值系统

    void Start()
    {
        playerController = GetComponent<PlayerController>(); // 获取玩家控制器
        playerValue = GetComponent<PlayerValue>();           // 获取玩家的健康与饥饿值
        originalHealth = playerValue.CurrentHealth;
        originalHunger = playerValue.CurrentEnergy;
        screenOverlay.gameObject.SetActive(false);  // 默认不显示黑色遮罩
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L)) // 当按下L键时
        {
            StartCoroutine(TrySleep());
        }
    }

    IEnumerator TrySleep()
    {
        bool isNearHome = false;

        // 遍历所有tag为"Home"的物体
        GameObject[] homeObjects = GameObject.FindGameObjectsWithTag("Home");
        foreach (var home in homeObjects)
        {
            float distanceToHome = Vector3.Distance(transform.position, home.transform.position);
            if (distanceToHome <= sleepRange)
            {
                isNearHome = true;
                break;
            }
        }

        if (isNearHome)
        {
            // 如果玩家在Home范围内，开始睡觉过程
            isSleeping = true;
            Debug.Log("在Home范围内，开始睡觉。");

            // 锁定玩家输入

            // 屏幕渐渐变暗
            float elapsedTime = 0f;
            while (elapsedTime < sleepTime)
            {
                elapsedTime += Time.deltaTime;
                screenOverlay.gameObject.SetActive(true);  // 显示黑色遮罩
                screenOverlay.color = new Color(0f, 0f, 0f, Mathf.Clamp01(elapsedTime / sleepTime) * darkSpeed);
                yield return null;
            }

            // 屏幕完全变黑后，立即执行恢复血量和减少饥饿值
            playerValue.CurrentHealth = Mathf.Min(playerValue.CurrentHealth + 50, playerValue.maxHealth);  // 恢复血量
            playerValue.CurrentEnergy = Mathf.Max(playerValue.CurrentEnergy - 20, 0);  // 减少饥饿值，确保不小于0

            Debug.Log("睡觉结束，血量恢复50，饥饿值减少20。");

            // 屏幕渐亮
            elapsedTime = 0f;
            while (elapsedTime < sleepTime)
            {
                elapsedTime += Time.deltaTime;
                screenOverlay.color = new Color(0f, 0f, 0f, Mathf.Clamp01(1 - elapsedTime / sleepTime) * darkSpeed);
                yield return null;
            }

            // 恢复UI设置
            screenOverlay.gameObject.SetActive(false); // 隐藏黑色遮罩
            isSleeping = false;
        }
        else
        {
            Debug.Log("没有在Home范围内，无法睡觉。");
        }
    }
}
