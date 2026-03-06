using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickObject : MonoBehaviour
{
    [Header("相对拾取者位置")]
    public float x = 0;
    public float y = 0;
    public float z = 0;

    private See seeScript; // 引用 See 脚本

    private Rigidbody selfBody;
    // Start is called before the first frame update
    void Start()
    {
        // 获取 See 脚本组件
        seeScript = GetComponent<See>();

        selfBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame

    // 延时操作
    private IEnumerator DelayAction(Transform picker)
    {
        // 等待 0.5 秒
        yield return new WaitForSeconds(0.4f);

        // 延时后执行拾取操作
        Debug.Log("延时 0.4 秒后，执行拾取操作！");

        selfBody.isKinematic = true; // 禁用物理模拟
        transform.SetParent(picker); // 设置拾取者为父对象
        transform.localPosition = new Vector3(x, y, z); // 调整相对于拾取者的位置
        selfBody.transform.rotation = Quaternion.Euler(Vector3.zero);  // 设置物体旋转为零（正向）

        // 通知 See 脚本物体被拾取
        seeScript.OnPickedUp(true);
    }
    public void OnPickup(Transform picker)
    {
        StartCoroutine(DelayAction(picker)); // 启动延时协程，传递拾取者的 Transform
    }

    public void OnDrop()
    {
        // 使物体垂直掉落
        selfBody.transform.SetParent(null);  // 解除父子关系
        selfBody.isKinematic = false;  // 恢复物理效果
        selfBody.velocity = Vector3.zero;  // 归零速度
        selfBody.angularVelocity = Vector3.zero;  // 归零旋转速度

        // 重置物体的角度，使其正过来
        selfBody.transform.rotation = Quaternion.Euler(Vector3.zero);  // 设置物体旋转为零（正向）

        seeScript.OnPickedUp(false);
    }


}
