using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    [Header("食物恢复的饥饿值")]
    public float hungerRecoveryAmount = 20f; // 每个食物恢复的饥饿值

    // 被吃时调用的方法
    public void Consume()
    {
        // 2.5秒后销毁物体
        Destroy(gameObject, 2.5f);

        // 这里可以添加额外的效果，比如播放动画或特效
        Debug.Log("食物被吃了，将在2.5秒后消失。");
    }
}
