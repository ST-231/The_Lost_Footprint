using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class See : MonoBehaviour
{
    private Renderer objectRenderer; // 渲染器
    private Material originalMaterial; // 原始材质
    public Material glowMaterial; // 光晕材质

    private bool isHighlighted = false; // 是否高亮

    void Start()
    {
        // 获取物体的渲染器和原始材质
        objectRenderer = GetComponent<Renderer>();
        originalMaterial = objectRenderer.material;
    }

    void Update()
    {
        if (!isHighlighted && objectRenderer.material != originalMaterial)
        {
            // 恢复原始材质
            objectRenderer.material = originalMaterial;
        }
    }

    public void Highlight()
    {
        if (glowMaterial != null)
        {
            // 设置为光晕材质
            objectRenderer.material = glowMaterial;
            isHighlighted = true;
        }
    }

    public void RemoveHighlight()
    {
        // 恢复为原始材质
        objectRenderer.material = originalMaterial;
        isHighlighted = false;
    }

    // 当物体被拾取时，切换材质
    public void OnPickedUp(bool isPickedUp)
    {
        if (isPickedUp)
        {
            // 如果物体被拾取，恢复原始材质
            RemoveHighlight();
        }
        else
        {
            // 如果物体没有被拾取，设置为高亮
            Highlight();
        }
    }
}
