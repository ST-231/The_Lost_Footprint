using UnityEngine;

public class FindAudioListeners : MonoBehaviour
{
    void Start()
    {
        // 查找所有 AudioListener 组件
        AudioListener[] audioListeners = FindObjectsOfType<AudioListener>();

        // 输出所有 AudioListener 组件所在的对象
        if (audioListeners.Length > 0)
        {
            foreach (var listener in audioListeners)
            {
                Debug.Log("找到 AudioListener 在对象: " + listener.gameObject.name);
            }
        }
        else
        {
            Debug.Log("没有找到 AudioListener 组件");
        }
    }
}
