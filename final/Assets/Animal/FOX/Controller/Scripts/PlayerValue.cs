using System.Collections;  // 引入 System.Collections 命名空间，解决 IEnumerator 问题
using UnityEngine;
using UnityEngine.UI;  // 引入 UI 模块
using UnityEngine.SceneManagement;  // 引入场景管理模块
public class PlayerValue : MonoBehaviour
{
    private Animator animator; // 玩家 Animator
    private FoxBaby baby;

    [Header("血量设置")]
    public float maxHealth = 100f;  // 最大血量
    public float CurrentHealth;     // 当前血量
    public float attackDamage = 25f; // 攻击伤害

    [Header("饥饿值设置")]
    public float Energy = 150; // 最大饥饿值
    public float CurrentEnergy = 150; // 当前饥饿值
    public float energyDrainRate = 0.1f; // 每秒消耗的饥饿值
    public float energyDamageRate = 2f; // 饥饿值为0时每秒扣血量

    public bool ising = false; // 是否正在吃东西/喝水
    private float Timer = 0f; // 计时器
    private Vector3 StartPosition; // 记录喝水/进食开始时的位置
    private Vector3 previousPosition; // 上一帧的位置

    // UI 组件
    public GameObject deathPanel;  // 死亡面板
    public Button exitButton;      // 退出按钮

    void Start()
    {
        CurrentHealth = maxHealth; // 初始化血量
        previousPosition = transform.position; // 初始化上一帧的位置
        animator = GetComponent<Animator>();
        baby = GetComponent<FoxBaby>();

        // 确保一开始面板是隐藏的
        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }

        // 为退出按钮绑定点击事件
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitGame);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) // 喂食狐狸宝宝
        {
            FeedFoxBaby();
        }

        // 检查是否按下 J 键
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (Vector3.Distance(transform.position, previousPosition) < 0.01f) // 检查是否几乎没有移动
            {
                EatFood();
            }
            else
            {
                Debug.Log("无法进食：角色在移动！");
            }
        }

        // 如果正在吃东西，检查是否移动
        if (ising)
        {
            if (Vector3.Distance(transform.position, StartPosition) > 0.01f) // 如果位置变化
            {
                ising = false; // 取消进食状态
                Debug.Log("进食中断：角色移动！");
            }
        }

        HandleEnergy();
        HandleHealthDrain(); // 处理饥饿值为0时扣血

        // 更新上一帧位置
        previousPosition = transform.position;

        // 进食计时器
        if (ising)
        {
            Timer += Time.deltaTime;
            if (Timer >= 3f) // 3秒后结束进食状态
            {
                ising = false;
                Timer = 0f;
            }
        }
    }

    public void TakeDamage(float damageAmount)
    {
        CurrentHealth -= damageAmount; // 扣除血量
        if (CurrentHealth <= 0)
        {
            Die(); // 玩家死亡处理
        }
        else
        {
            animator.SetTrigger("Hurt");
            Debug.Log("玩家受伤，播放受伤动画");
        }
    }

    private void Die()
    {
        // 玩家死亡逻辑
        Debug.Log("玩家死亡！");

        // 启动协程，延迟6秒显示死亡面板
        StartCoroutine(ShowDeathPanelAfterDelay(6f));
    }

    // 协程：延迟显示死亡面板
    private IEnumerator ShowDeathPanelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // 等待指定时间

        if (deathPanel != null)
        {
            deathPanel.SetActive(true); // 激活死亡面板
        }
    }

    #region 自动扣除数值
    private void HandleEnergy()
    {
        if (!ising) // 如果正在吃东西，则暂停饥饿值减少
        {
            CurrentEnergy = Mathf.Max(CurrentEnergy - energyDrainRate * Time.deltaTime, 0);
        }
    }

    private void HandleHealthDrain()
    {
        // 当饥饿值为零时，按一定速率扣血
        if (CurrentEnergy == 0)
        {
            CurrentHealth -= energyDamageRate * Time.deltaTime;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, maxHealth); // 确保血量不低于零
        }
    }
    #endregion

    #region 进食逻辑

    private void FeedFoxBaby()
    {
        // 查找标签为 "Baby" 的狐狸宝宝对象
        GameObject foxBabyObject = GameObject.FindWithTag("Baby");

        if (foxBabyObject != null)
        {
            // 计算玩家与狐狸宝宝之间的距离
            float distanceToFoxBaby = Vector3.Distance(transform.position, foxBabyObject.transform.position);

            // 判断狐狸宝宝是否在玩家的正面
            Vector3 directionToFoxBaby = (foxBabyObject.transform.position - transform.position).normalized;
            float dotProduct = Vector3.Dot(transform.forward, directionToFoxBaby);  // 计算夹角的余弦值

            // 如果狐狸宝宝距离玩家小于1且在正面（dotProduct大于0）
            if (distanceToFoxBaby < 1f && dotProduct > 0)
            {
                // 获取狐狸宝宝的脚本
                FoxBaby foxBaby = foxBabyObject.GetComponent<FoxBaby>();

                if (foxBaby != null)
                {
                    // 减少玩家的饥饿值（每次喂食减少5点）
                    CurrentEnergy = Mathf.Max(CurrentEnergy - 5, 0); // 确保不为负

                    // 调用狐狸宝宝恢复饥饿值的方法
                    foxBaby.RestoreHunger();

                    Debug.Log("喂食狐狸宝宝，减少玩家的饥饿值并恢复狐狸宝宝的饥饿值");
                }
            }
            else
            {
                Debug.Log("狐狸宝宝不在喂食范围内或不在正面");
            }
        }
    }

    private void EatFood()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f; // 从角色脚下稍微偏上一点的地方发射射线

        RaycastHit hit;
        // 射线检测
        if (Physics.Raycast(rayOrigin, transform.forward, out hit, 0.5f))
        {
            // 如果碰撞到的是一个标签为 Food 的物体
            if (hit.collider.CompareTag("Food"))
            {
                // 获取食物上的 Food 脚本，恢复饥饿值
                Food food = hit.collider.GetComponent<Food>();

                if (food != null)
                {
                    CurrentEnergy += food.hungerRecoveryAmount; // 恢复饥饿值
                    CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0f, Energy); // 确保饥饿值不超过最大值

                    // 输出日志
                    Debug.Log("吃了食物，恢复饥饿值：" + food.hungerRecoveryAmount);
                    food.Consume();

                    // 启动进食计时器，停止饥饿值减少
                    ising = true;
                    Timer = 0f;
                    StartPosition = transform.position; // 记录进食开始时的位置
                }
            }
        }
    }
    #endregion

    // 退出游戏的逻辑
    private void ExitGame()
    {
        Debug.Log("退出游戏！");
        Application.Quit();
    }
}