using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moveposition : MonoBehaviour
{
    public List<Transform> waypoints;  // 途经点的列表
    public float speed = 2.0f;         // 移动速度
    private int currentWaypointIndex = 0;  // 当前目标点的索引
    public Transform player;  // 玩家对象，用来检测与玩家的距离
    public float detectionRadius = 5.0f;  // 玩家与物体之间的检测距离

    private bool isWaiting = false; // 是否在等待玩家靠近

    // Start is called before the first frame update
    void Start()
    {
        // 一开始就停在第一个目标点，不自动移动
        transform.position = waypoints[0].position;
    }

    // Update is called once per frame
    void Update()
    {
        // 检查是否有途经点
        if (waypoints.Count == 0) return;

        // 获取当前目标点
        Transform target = waypoints[currentWaypointIndex];

        // 计算物体与玩家的距离
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (!isWaiting)
        {
            // 物体到达目标点时，停止移动并开始等待玩家靠近
            if (transform.position == target.position)
            {
                isWaiting = true;  // 等待玩家靠近
            }
            else
            {
                // 物体平滑移动到目标点
                float step = speed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, target.position, step);
            }
        }
        else
        {
            // 如果物体在目标点等待，检查玩家是否进入检测范围
            if (distanceToPlayer <= detectionRadius)
            {
                // 如果玩家足够近，开始移动到下一个目标点
                currentWaypointIndex++;

                // 如果到达最后一个目标点，停止移动（或循环）
                if (currentWaypointIndex >= waypoints.Count)
                {
                    // 选择是否重复（循环），或者禁用脚本
                    // currentWaypointIndex = 0; // 循环
                    enabled = false;  // 停止移动
                }
                else
                {
                    // 继续前往下一个目标点
                    isWaiting = false;
                }
            }
        }
    }
}
