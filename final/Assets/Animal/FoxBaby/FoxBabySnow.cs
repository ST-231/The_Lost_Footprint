using Fox.Controller;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class FoxBabySnow : MonoBehaviour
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

    [Header("UI面板")]
    public GameObject panel; // 用来显示的UI面板

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.Find("FOX-3Snow").GetComponent<PlayerController>();
        agent = GetComponent<NavMeshAgent>();

        panel.SetActive(false); // 初始时隐藏面板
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
        if (Input.GetMouseButtonDown(1))
        {
            CallFox();
        }

        // 如果小狐狸被呼唤并且距离足够近，就开始移动
        if (isCalled && Vector3.Distance(transform.position, player.transform.position) <= callDistance)
        {
            MoveTowardsPlayer();
        }

        // 距离判断，显示面板
        if (Vector3.Distance(transform.position, player.transform.position) <= 2f)
        {
            ShowPanel();
        }
        else
        {
            HidePanel();
        }
    }

    private void CallFox()
    {
        if (Vector3.Distance(transform.position, player.transform.position) <= callDistance)
        {
            isCalled = true;
            Debug.Log("狐狸宝宝被呼唤！");
        }
    }

    private void MoveTowardsPlayer()
    {
        if (!isDeaded && isCalled)
        {
            isChasing = true;
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);
            animator.SetBool("isChasingPlayer", true);
            if (isChasing && Vector3.Distance(transform.position, player.transform.position) <= 2)
            {
                isCalled = false;
                isChasing = false;
                agent.isStopped = true;
                animator.SetBool("isChasingPlayer", false);
            }
        }
    }

    private void Chasing()
    {
        if (isDeaded) return;

        if (Vector3.Distance(transform.position, player.transform.position) >= 8)
        {
            animator.SetBool("isChasingPlayer", false);
            agent.isStopped = true;
            return;
        }
        else
        {
            isChasing = true;
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);
            animator.SetBool("isChasingPlayer", true);
        }

        if (isChasing && Vector3.Distance(transform.position, player.transform.position) <= 2)
        {
            isChasing = false;
            agent.isStopped = true;
            animator.SetBool("isChasingPlayer", false);
        }
    }

    // 显示UI面板
    private void ShowPanel()
    {
        if (panel != null && !panel.activeSelf)
        {
            panel.SetActive(true);
        }
    }

    // 隐藏UI面板
    private void HidePanel()
    {
        if (panel != null && panel.activeSelf)
        {
            panel.SetActive(false);
        }
    }

    public void TakeDamage(float attackValue)
    {
        if (isDeaded) return;

        CurrentHealth = Mathf.Max(CurrentHealth - attackValue, 0);

        if (CurrentHealth <= 0)
        {
            Die();
            return;
        }

        lastDamageTime = Time.time;
        Debug.Log("狐狸宝宝受伤！");
        animator.SetTrigger("isDamaged");
    }

    private void Die()
    {
        isDeaded = true;
        animator.SetBool("Die", true);
        agent.isStopped = true;
        Debug.Log("狐狸宝宝死亡！");

        Invoke("DestroyFoxBaby", 5f);
    }

    private void DestroyFoxBaby()
    {
        Destroy(gameObject);
    }

    private void RestoreHealth()
    {
        if (CurrentEnergy > 0 && CurrentHealth < Health)
        {
            CurrentHealth = Health;
            Debug.Log("狐狸宝宝血量已恢复！");
        }
    }

    public void RestoreHunger()
    {
        CurrentEnergy = Mathf.Min(CurrentEnergy + 10, Energy);
        Debug.Log("狐狸宝宝饥饿值已恢复！当前饥饿值: " + CurrentEnergy);
    }
}