using System.Collections;
using UnityEngine;

public class PickBaby : MonoBehaviour
{
    private Animator animator;
    private Rigidbody selfBody;
    private Collider objectCollider;  // 用于保存碰撞体
    private bool isPickedUp = false;  // 标记物体是否被拾取

    [Header("相对于拾取者的位置")]
    public float x = 0;
    public float y = 0;
    public float z = 0;

    private Transform picker;  // 用于保存拾取者的 Transform

    // Start is called before the first frame update
    void Start()
    {
        selfBody = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        objectCollider = GetComponent<Collider>();  // 获取物体的碰撞体
    }

    private void Update()
    {
        if (isPickedUp && picker != null)
        {
            // 物体跟随拾取者移动
            transform.position = picker.position + new Vector3(x, y, z);  // 设置相对于拾取者的位置

            // 保持物体 Z 轴水平向上，调整旋转
            Vector3 desiredForward = picker.forward;  // 获取拾取者的前向（X轴方向）
            Vector3 desiredUp = Vector3.up;  // 保持 Z 轴为向上方向

            // 构建一个新的旋转，使得 Z 轴水平向上
            Quaternion desiredRotation = Quaternion.LookRotation(desiredForward, desiredUp);
            transform.rotation = desiredRotation;  // 应用新的旋转
        }
    }

    private IEnumerator DelayAction(Transform newPicker)
    {
        yield return new WaitForSeconds(0.4f);

        // 禁用物理模拟
        selfBody.isKinematic = true;
        // 禁用碰撞体，防止卡在地形上
        objectCollider.enabled = false;

        // 启用动画
        animator.SetBool("isPicked", true);

        // 设置拾取者
        picker = newPicker;
        isPickedUp = true;  // 标记物体已经被拾取
    }

    public void OnPickup(Transform newPicker)
    {
        StartCoroutine(DelayAction(newPicker));  // 启动延时协程，传递拾取者的 Transform
    }

    public void OnDrop()
    {
        // 恢复物理模拟和碰撞体
        isPickedUp = false;
        picker = null;  // 解除拾取者引用
        selfBody.isKinematic = false;
        objectCollider.enabled = true;
        animator.SetBool("isPicked", false);

        // 归零速度和旋转速度
        selfBody.velocity = Vector3.zero;
        selfBody.angularVelocity = Vector3.zero;

        // 如果物体仍然滑动，可以施加一个瞬时的停止力
        selfBody.AddForce(-selfBody.velocity * 10f, ForceMode.Impulse);  // 强制停止滑动
    }
}
