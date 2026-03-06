using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fox.Controller; // 引入 PlayerState 的命名空间

public class FoxplayerAudio : MonoBehaviour
{
    public AudioSource 脚步声音; // 脚步声音
    public AudioSource 叫声声音; // 叫声音
    public AudioSource 受击声音; // 受击声音
    public AudioSource 攻击声音; // 攻击声音
    private PlayerState playerState; // 获取玩家状态

    private bool hasPlayedFootstep = false; // 标记是否已经播放过脚步声

    void Start()
    {
        // 获取 PlayerState 组件
        playerState = GetComponent<PlayerState>();
        if (playerState == null)
        {
            Debug.LogError("未找到 PlayerState 组件，请确保挂载正确！");
        }
    }

    void Update()
    {
    }

    private void 脚步声()
    {
        // 检查是否在 Running 或 Sprinting 状态
        if (playerState.CurrentPlayerMovementState == PlayerMovementState.Running ||
            playerState.CurrentPlayerMovementState == PlayerMovementState.Sprinting)
        {
            // 播放脚步声
            脚步声音.Play();
        }
    }

    public void 叫声()
    {
        叫声声音.Play();
    }

    public void 受击()
    {
        受击声音.Play();
    }
    public void 攻击()
    {
        攻击声音.Play();
    }
}
