using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompositeHouse : MonoBehaviour
{
    public float triggerRadius = 5f; // 设置检测范围
    public int requiredBranches = 5; // 合成需要的树枝数量
    public GameObject housePrefab;  // 合成生成的房子模型
    public GameObject triggerArea;  // 触发区域的空物体

    private Collider triggerCollider;

    [Header("Nearby Branches")]
    [Tooltip("当前范围内的树枝数量")]
    public int branchesInRangeCount = 0;  // 可视化显示当前范围内的树枝数量

    void Start()
    {
        // 获取挂在树枝底下的空物体的Collider
        triggerCollider = triggerArea.GetComponent<Collider>();
    }

    void Update()
    {
        // 获取触发器范围内的所有树枝
        Collider[] hitColliders = Physics.OverlapSphere(triggerArea.transform.position, triggerRadius, LayerMask.GetMask("Branch"));
        List<GameObject> branchesInRange = new List<GameObject>();

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Branch"))
            {
                branchesInRange.Add(hitCollider.gameObject);
            }
        }

        // 更新范围内的树枝数量
        branchesInRangeCount = branchesInRange.Count;

        // 检查是否达到了需要的树枝数量
        if (branchesInRange.Count >= requiredBranches)
        {
            // 合成新物品并移除树枝
            foreach (GameObject branch in branchesInRange)
            {
                Destroy(branch); // 销毁树枝
            }

            // 生成新的物品
            Instantiate(housePrefab, transform.position, Quaternion.identity);
        }
    }

    void OnDrawGizmosSelected()
    {
        // 可视化范围
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(triggerArea.transform.position, triggerRadius);
    }
}
