using Fox.Controller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FoxBaby : MonoBehaviour
{
    [Header("狐狸宝宝属性")]
    public float Health = 50; // 最大健康值
    public float CurrentHealth = 50; // 当前健康值
    public float Energy = 50; // 饥饿值
    public float CurrentEnergy = 50; // 当前饥饿值

    private Animator animator;
    private NavMeshAgent agent;
    private PlayerController player;
    private bool isDeaded;
    private bool isChasing;
    private float lastDamageTime; // 上一次受到伤害的时间
    private float damageCooldown = 10f; // 停止受伤后血量恢复的冷却时间
    private float hungerDecayRate = 0.1f; // 饥饿值减少速率
    private float healthDecayRate = 2f; // 饥饿值为零时，血量下降速率
    private bool isCalled = false; // 标记是否被呼唤
    public float callDistance = 10f;  // 小狐狸被呼唤的最大距离


    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.Find("FOX-3").GetComponent<PlayerController>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        Chasing();

        // 每秒减少饥饿值
        if (!isDeaded && CurrentEnergy > 0)
        {
            CurrentEnergy = Mathf.Max(CurrentEnergy - hungerDecayRate * Time.deltaTime, 0); // 饥饿值逐渐减少
        }

        // 如果饥饿值为零，血量开始减少
        if (CurrentEnergy <= 0)
        {
            CurrentHealth = Mathf.Max(CurrentHealth - healthDecayRate * Time.deltaTime, 0); // 健康值逐渐减少
        }

        // 如果停止受伤超过冷却时间且饥饿值不为零，则恢复血量
        if (!isDeaded && Time.time - lastDamageTime >= damageCooldown && CurrentEnergy > 0)
        {
            RestoreHealth();
        }

        // 如果血量为零，狐狸宝宝饿死
        if (CurrentHealth <= 0)
        {
            Die();
        }

        // 右键触发小狐狸的呼唤
        if (Input.GetMouseButtonDown(1))  // 右键是 1
        {
            CallFox();
        }

        // 如果小狐狸被呼唤并且距离足够近，就开始移动
        if (isCalled && Vector3.Distance(transform.position, player.transform.position) <= callDistance)
        {
            MoveTowardsPlayer();
        }
    }

    private void CallFox()
    {
        // 如果狐狸宝宝距离玩家足够近
        if (Vector3.Distance(transform.position, player.transform.position) <= callDistance)
        {
            isCalled = true;  // 标记为已被呼唤
            Debug.Log("狐狸宝宝被呼唤！");
        }
    }

    private void MoveTowardsPlayer()
    {
        if (!isDeaded && isCalled)
        {
            // 设置小狐狸向玩家移动
            isChasing = true;
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);
            animator.SetBool("isChasingPlayer", true);  // 播放追逐动画
            if (isChasing)
            {
                // 非常近范围内
                if (Vector3.Distance(transform.position, player.transform.position) <= 2)
                {
                    isCalled = false;
                    isChasing = false;
                    agent.isStopped = true;
                    animator.SetBool("isChasingPlayer", false);
                }
            }
        }
    }


    private void Chasing()
    {
        // 死亡后不处理追逐
        if (isDeaded)
        {
            return;
        }

        // 范围外
        if (Vector3.Distance(transform.position, player.transform.position) >= 8)
        {
            animator.SetBool("isChasingPlayer", false);
            agent.isStopped = true;
            return;
        }
        // 范围内
        else
        {
            isChasing = true;
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);
            animator.SetBool("isChasingPlayer", true);
        }

        if (isChasing)
        {
            // 非常近范围内
            if (Vector3.Distance(transform.position, player.transform.position) <= 2)
            {
                isChasing = false;
                agent.isStopped = true;
                animator.SetBool("isChasingPlayer", false);
            }
        }
    }

    // 受伤方法
    public void TakeDamage(float attackValue)
    {
        if (isDeaded) return; // 如果已经死亡，不处理受伤逻辑

        CurrentHealth = Mathf.Max(CurrentHealth - attackValue, 0); // 确保健康值不为负数

        if (CurrentHealth <= 0)
        {
            Die();
            return;
        }

        lastDamageTime = Time.time; // 更新上一次受伤时间
        Debug.Log("狐狸宝宝受伤！");
        animator.SetTrigger("isDamaged"); // 触发受伤动画
    }

    private void Die()
    {
        isDeaded = true;
        animator.SetBool("Die", true);
        agent.isStopped = true; // 停止所有导航行为
        Debug.Log("狐狸宝宝死亡！");

        // 延时5秒后销毁小狐狸
        Invoke("DestroyFoxBaby", 5f);
    }

    // 延时销毁小狐狸的方法
    private void DestroyFoxBaby()
    {
        Destroy(gameObject); // 销毁小狐狸的游戏对象
    }


    // 血量恢复方法
    private void RestoreHealth()
    {
        if (CurrentEnergy > 0 && CurrentHealth < Health) // 只有当饥饿值不为零时才能恢复血量
        {
            CurrentHealth = Health; // 恢复满血
            Debug.Log("狐狸宝宝血量已恢复！");
        }
    }
    // 回复饥饿值的方法
    public void RestoreHunger()
    {
        // 每次调用增加10饥饿值，最大值为50
        CurrentEnergy = Mathf.Min(CurrentEnergy + 10, Energy); // 确保饥饿值不会超过最大值

        Debug.Log("狐狸宝宝饥饿值已恢复！当前饥饿值: " + CurrentEnergy);
    }

}