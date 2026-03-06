using Fox.Controller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace R.Control
{
    public class Rabbit : MonoBehaviour
    {
        private Animator animator; // 动画控制器
        private PlayerController player;
        private PlayerValue value;
        [Header("敌人属性")]
        public float maxHealth = 200;
        public float currentHealth = 200;
        private PlayerController fox;

        [Header("寻路点设定")]
        public Transform Line;
        public List<Transform> location;
        private NavMeshAgent agent;
        public int index = 0;

        [Header("逃跑设置")]
        private float baseSpeed; // 记录基础速度
        private bool isRuning; // 追逐状态切换

        [Tooltip("逃跑速度")]
        public float chasingSpeed = 5f;

        [Header("视线角度设置")]
        [Tooltip("允许看见玩家的角度范围（度数）")]
        public float chaseAngle = 120f; // 默认追逐角度为 120 度

        [Header("逃跑范围设置")]
        [Tooltip("允许逃跑的最大距离")]
        public float chaseRange = 8f; // 默认追逐范围为 8 米

        [Header("肉块模型")]
        public GameObject meatPrefab;  // 肉块模型

        private bool isDead = false;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            player = GameObject.Find("FOX-3").GetComponent<PlayerController>();
            value = player.GetComponent<PlayerValue>(); // 获取玩家的健康系统
            InitializeLine();
            MoveToNextLoc();

            // 记录基础速度
            baseSpeed = agent.speed;
        }

        void Update()
        {
            if (isDead) return; // 死亡时直接返回，不执行任何逻辑

            UpdateAnimation();
            Run();

            // 检测到达目标点，移动到下一个点
            if (!isRuning && agent.remainingDistance < 0.2f && !agent.pathPending)
            {
                StartCoroutine(PatrolWithPause());
            }
        }

        private IEnumerator PatrolWithPause()
        {
            while (!isRuning && !isDead) // 添加死亡状态检查
            {
                if (agent.remainingDistance < 0.2f && !agent.pathPending)
                {
                    Debug.Log($"到达巡逻点 {index}，等待中...");
                    yield return new WaitForSeconds(Random.Range(2, 5)); // 停留 2-5 秒
                    MoveToNextLoc();
                }
                yield return null;
            }
        }

        // 初始化巡逻路线
        void InitializeLine()
        {
            foreach (Transform child in Line)
            {
                location.Add(child);
            }
        }

        private void Run()
        {

            // 计算玩家相对兔子的方向和距离
            Vector3 directionToPlayer = (player.transform.position - transform.position).normalized;
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            float dotProduct = Vector3.Dot(transform.forward, directionToPlayer);

            // 如果距离小于4米，无论是否在视角内，都逃跑
            if (distanceToPlayer < 4f)
            {
                StartRunning();
                return;
            }

            // 通过 Inspector 手动设置视线角度
            float angleThreshold = Mathf.Cos(chaseAngle * Mathf.Deg2Rad);

            // 如果玩家进入视线范围和逃跑距离
            if (distanceToPlayer <= chaseRange && dotProduct > angleThreshold)
            {
                StartRunning();
            }
            else
            {
                StopRunning();
            }
        }


        private void StartRunning()
        {

            isRuning = true;
            agent.isStopped = false; // 确保导航是可用的
            agent.speed = chasingSpeed;
            Debug.Log("兔子开始逃跑！");

            // 计算逃跑方向（远离玩家）
            Vector3 fleeDirection = (transform.position - player.transform.position).normalized;
            Vector3 fleeTarget = transform.position + fleeDirection * 10f; // 固定逃跑距离为 5f

            // 检测导航网格上的目标点
            if (NavMesh.SamplePosition(fleeTarget, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
            else
            {
                Debug.LogWarning("无法找到合适的逃跑位置！");
            }
        }

        private void StopRunning()
        {
            // 只有在兔子已经逃跑并且不再需要逃跑时才停止
            if (!isRuning) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distanceToPlayer > chaseRange) // 只有玩家远离兔子时才停止逃跑
            {
                isRuning = false;
                agent.speed = baseSpeed; // 恢复基础速度
                Debug.Log("兔子停止逃跑，恢复巡逻！");
                MoveToNextLoc();
            }
        }


        public void TakeDamage(float attackValue)
        {
            if (isDead) return; // 如果已经死亡，不处理受伤逻辑

            currentHealth = Mathf.Max(currentHealth - attackValue, 0); // 确保健康值不为负数

            if (currentHealth <= 0)
            {
                Die();
                return;
            }

            Debug.Log("兔子受伤！");
            animator.SetTrigger("isDamaged"); // 触发受伤动画

            if (!isRuning)
            {
                StartRunning();
            }
        }

        private void Die()
        {
            isDead = true;
            animator.SetBool("Die", true);
            agent.isStopped = true; // 停止所有导航行为
            Debug.Log("兔子死亡！");

            // 延时5秒后销毁兔子并生成肉块模型
            Invoke("SpawnMeat", 5f);
        }

        private void SpawnMeat()
        {
            // 替换为肉块模型
            GameObject meat = Instantiate(meatPrefab, transform.position, transform.rotation);
            Destroy(gameObject); // 销毁兔子的游戏对象
        }


        private void RecoverFromDamage()
        {
            // 动画结束后恢复移动
            agent.isStopped = false; // 恢复行动
            Debug.Log("兔子恢复正常行为！");
        }

        // 移动到下一个巡逻点
        void MoveToNextLoc()
        {
            if (isRuning) return; // 如果正在追逐，不更新巡逻目标

            int previousIndex = index;
            while (true)
            {
                index = Random.Range(0, location.Count); // 随机选择索引
                if (index != previousIndex) break; // 如果新点与当前点不同，则退出循环
            }

            agent.destination = location[index].position;
            Debug.Log($"Moving to point {index}");
        }

        // 更新动画
        void UpdateAnimation()
        {
            // 计算移动方向
            Vector3 velocity = agent.velocity;
            Vector3 localVelocity = transform.InverseTransformDirection(velocity);

            float inputX = localVelocity.x; // 水平方向
            float inputY = localVelocity.z; // 前后方向

            animator.SetFloat("inputX", inputX);
            animator.SetFloat("inputY", inputY);

            // 切换移动/停止状态
            animator.SetBool("Move", velocity.magnitude > 0.1f);
        }

    }
}
