using Fox.Controller;
using System.Collections.Generic;
using UnityEngine.AI;
using UnityEngine;
using System.Collections;
using UnityEngine.TextCore.Text;

namespace B.Control
{
    public class Bear : MonoBehaviour
    {
        private Animator animator; // 动画控制器
        private PlayerController player;
        private PlayerValue value;
        private PlayerController fox;
        private FoxBaby baby;

        [Header("敌人属性")]
        public float maxHealth = 200;
        public float currentHealth = 200;

        [Header("寻路点设定")]
        public Transform Line;
        public List<Transform> location;
        private NavMeshAgent agent;
        public int index = 0;

        [Header("追逐设置")]
        private float baseSpeed; // 记录基础速度
        private bool isAttacking = false;
        private bool isChasing; // 追逐状态切换

        [Tooltip("追逐速度")]
        public float chasingSpeed = 5f;

        [Header("追逐角度设置")]
        [Tooltip("允许追逐的角度范围（度数）")]
        public float chaseAngle = 120f; // 默认追逐角度为 120 度

        [Header("追逐范围设置")]
        [Tooltip("允许追逐的最大距离")]
        public float chaseRange = 8f; // 默认追逐范围为 8 米

        [Tooltip("停止追逐的最小距离")]
        public float stopChaseDistance = 0.3f; // 默认停止追逐距离

        [Header("攻击设置")]
        [Tooltip("熊的攻击力")]
        public float attackDamage = 20f; // 熊攻击造成的伤害
        [Tooltip("攻击范围的角度")]
        public float attackAngle = 60f; // 默认攻击前方 60 度
        [Tooltip("攻击范围的距离")]
        public float attackRange = 1f; // 默认攻击范围为 1 米
        [Tooltip("熊转向玩家的速度")]
        public float rotationSpeed = 5f;

        // 追逐目标
        public Transform targetA; // 追逐目标A
        public Transform targetB; // 追逐目标B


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
            UpdateAnimation();
            Chasing();

            // 检测到达目标点，移动到下一个点
            if (agent.remainingDistance < 0.2f && !agent.pathPending)
            {
                MoveToNextLoc();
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

        private void Chasing()
        {
            // 先检测范围内的目标 A（比如狐狸宝宝），再检测玩家
            Transform target = null;

            // 检测范围内的目标 A
            if (targetA != null && Vector3.Distance(transform.position, targetA.position) <= chaseRange)
            {
                target = targetA;
            }
            // 如果范围内没有目标 A，检测玩家
            else if (Vector3.Distance(transform.position, player.transform.position) <= chaseRange)
            {
                target = player.transform;
            }

            // 如果没有任何目标在追逐范围内，开始巡逻
            if (target == null)
            {
                if (isChasing && !isAttacking)
                {
                    isChasing = false;
                    agent.speed = baseSpeed; // 恢复基础速度
                    MoveToNextLoc(); // 开始巡逻
                }
                return;
            }

            // 计算与目标的距离和方向
            Vector3 directionToTarget = (target.position - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, target.position);
            float dotProduct = Vector3.Dot(transform.forward, directionToTarget);

            // 通过 Inspector 手动设置追逐视野角度
            float angleThreshold = Mathf.Cos(chaseAngle * Mathf.Deg2Rad);

            // 如果目标超出追逐范围或在背面
            if (distanceToTarget >= chaseRange || dotProduct < angleThreshold)
            {
                if (isChasing && !isAttacking) // 如果没有在攻击时才恢复巡逻
                {
                    isChasing = false;
                    agent.speed = baseSpeed; // 恢复基础速度
                    MoveToNextLoc(); // 开始巡逻
                }
                return;
            }

            // 如果目标进入非常近的范围，触发攻击动画
            if (distanceToTarget <= stopChaseDistance)
            {
                float attackAngleThreshold = Mathf.Cos(attackAngle * Mathf.Deg2Rad); // 攻击角度范围

                if (dotProduct >= attackAngleThreshold && !isAttacking)
                {
                    isAttacking = true; // 设置为攻击状态
                    agent.isStopped = true; // 停止追逐
                    animator.SetTrigger("Attack"); // 播放攻击动画

                    // 根据目标类型调用不同的攻击方法
                    if (target.CompareTag("Player")) // 如果目标是玩家
                    {
                        PlayerValue playerTarget = target.GetComponent<PlayerValue>();
                        if (playerTarget.CurrentHealth > 0) // 只有在玩家健康值大于0时才攻击
                        {
                            StartCoroutine(DelayedAttackPlayer(playerTarget, 0.5f)); // 延迟攻击
                        }
                        else
                        {
                            isAttacking = false; // 停止攻击
                            agent.isStopped = false; // 恢复追逐
                        }
                    }
                    else if (target.CompareTag("Baby")) // 如果目标是狐狸宝宝
                    {
                        FoxBaby foxBabyTarget = target.GetComponent<FoxBaby>();
                        if (foxBabyTarget.CurrentHealth > 0) // 只有在狐狸宝宝健康值大于0时才攻击
                        {
                            StartCoroutine(DelayedAttackFoxBaby(foxBabyTarget, 0.5f)); // 延迟攻击
                        }
                        else
                        {
                            isAttacking = false; // 停止攻击
                            agent.isStopped = false; // 恢复追逐
                        }
                    }

                    return; // 停止执行后续追逐
                }
            }

            // 在追逐范围和正面视野内
            if (!isAttacking) // 如果没有攻击动画正在播放，则继续追逐
            {
                isChasing = true;
                agent.isStopped = false;
                agent.speed = chasingSpeed; // 追逐时速度翻倍
                agent.SetDestination(target.position); // 追逐目标
                Debug.Log($"追逐目标: {target.name}, 追逐速度: {agent.speed}");
            }
        }


        private IEnumerator DelayedAttackPlayer(PlayerValue target, float delay)
        {
            yield return new WaitForSeconds(delay); // 等待指定秒数

            // 检查玩家是否还活着
            if (target.CurrentHealth <= 0)
            {
                isAttacking = false;
                agent.isStopped = false; // 恢复追逐
                yield break; // 使用 yield break 结束协程
            }

            // 玩家攻击逻辑
            Vector3 directionToPlayer = (target.transform.position - transform.position).normalized;
            float distanceToPlayer = Vector3.Distance(transform.position, target.transform.position);
            float dotProduct = Vector3.Dot(transform.forward, directionToPlayer);
            float angleThreshold = Mathf.Cos(attackAngle * Mathf.Deg2Rad); // 攻击角度范围

            if (distanceToPlayer <= attackRange && dotProduct >= angleThreshold)
            {
                target.TakeDamage(attackDamage); // 扣除血量
                Debug.Log($"玩家被攻击，剩余血量: {target.CurrentHealth}");
            }
            else
            {
                Debug.Log("攻击未命中：目标已脱离攻击范围");
            }
        }


        private IEnumerator DelayedAttackFoxBaby(FoxBaby target, float delay)
        {
            yield return new WaitForSeconds(delay); // 等待指定秒数

            // 检查狐狸宝宝是否还活着
            if (target.CurrentHealth <= 0)
            {
                isAttacking = false;
                agent.isStopped = false; // 恢复追逐
                yield break; // 使用 yield break 结束协程
            }

            // 狐狸宝宝攻击逻辑
            Vector3 directionToFoxBaby = (target.transform.position - transform.position).normalized;
            float distanceToFoxBaby = Vector3.Distance(transform.position, target.transform.position);
            float dotProduct = Vector3.Dot(transform.forward, directionToFoxBaby);
            float angleThreshold = Mathf.Cos(attackAngle * Mathf.Deg2Rad); // 攻击角度范围

            if (distanceToFoxBaby <= attackRange && dotProduct >= angleThreshold)
            {
                target.TakeDamage(attackDamage); // 扣除血量
                Debug.Log($"狐狸宝宝被攻击，剩余健康: {target.CurrentHealth}");
            }
            else
            {
                Debug.Log("攻击未命中：目标已脱离攻击范围");
            }
        }




        // 调整朝向玩家的协程
        private IEnumerator RotateTowardsPlayer(Vector3 directionToPlayer)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            while (Quaternion.Angle(transform.rotation, targetRotation) > 1f) // 直到接近目标角度
            {
                if (isChasing && !isAttacking) // 如果追逐状态改变，停止转向
                {
                    yield break; // 中断协程，停止转向
                }
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
                yield return null; // 等待下一帧
            }
        }

        // 移动到下一个巡逻点
        void MoveToNextLoc()
        {
            if (isChasing) return; // 如果正在追逐，不更新巡逻目标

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

        //敌人受到伤害
        public void TakeDamage(float attackValue)
        {
            currentHealth -= attackValue;
            if (currentHealth <= 0)
            {
                animator.SetBool("Die", true);
            }
        }
        public void OnAttackAnimationComplete()
        {
            isAttacking = false;
            agent.isStopped = false; // 恢复追逐
            Debug.Log("攻击动画播放完毕，恢复追逐");
        }

    }
}