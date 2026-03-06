using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SightLine : MonoBehaviour
{
    public float rayLength = 5f;  // 射线的长度
    private See lastHighlightedObject = null; // 上一个高亮的物体

    void Update()
    {
        RaycastHit hit;
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f; // 在当前位置基础上向上偏移 0.1f

        // 发射射线
        if (Physics.Raycast(rayOrigin, transform.forward, out hit, rayLength))
        {
            // 检测到射线碰撞的物体
            GameObject hitObject = hit.collider.gameObject;

            // 获取物体的 See 脚本
            See seeScript = hitObject.GetComponent<See>();
            if (seeScript != null)
            {
                Debug.Log("识别到物体");
                // 如果之前有高亮物体，移除它的光晕
                if (lastHighlightedObject != null && lastHighlightedObject != seeScript)
                {
                    lastHighlightedObject.RemoveHighlight();
                }

                // 给当前物体加上光晕效果
                seeScript.Highlight();
                lastHighlightedObject = seeScript;  // 更新当前高亮的物体
            }
        }
        else
        {
            // 如果射线未碰到任何物体且之前有高亮物体，移除光晕效果
            if (lastHighlightedObject != null)
            {
                lastHighlightedObject.RemoveHighlight();
                lastHighlightedObject = null;  // 清除已高亮的物体
            }
        }
    }
}
