using UnityEngine;

public class Scene2GameManager : MonoBehaviour
{
    void Start()
    {
        // 检查是否存在有效的存档数据
        if (PlayerPrefs.HasKey("SaveDate"))
        {
            // 读取存档数据
            int savedDate = PlayerPrefs.GetInt("SaveDate", -1);  // 获取存档日期，如果没有存档则返回 -1
            int savedPause = PlayerPrefs.GetInt("SavePaused", 0);  // 获取存档的暂停状态，如果没有存档则返回 0（表示没有暂停）

            // 如果有存档数据，恢复游戏状态
            if (savedDate != -1)
            {
                // 设置日期
                Clock clock = FindObjectOfType<Clock>();
                if (clock != null)
                {
                    clock.SetDate(savedDate);  // 设置存档中的日期
                    clock.SetPaused(savedPause == 1);  // 设置暂停状态（1 表示暂停，0 表示继续）
                }
            }
            else
            {
                Debug.Log("No valid save data found.");
            }
        }
        else
        {
            Debug.Log("No save data found, starting fresh.");
        }
    }
}