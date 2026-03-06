using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Fox.UI
{
    public class PowerFollow : MonoBehaviour
    {
        public Transform followed;
        private Vector3 offset;
        private Vector3 followedScreen;
        private bool isRun;

        private void Awake()
        {
            //使用协程为了防止当播放画面变化，体力条与人物间距离出现偏差。
            StartCoroutine(Wait());
        }

        void Update()
        {
            if (isRun)
            {
                //将要跟随对象得世界坐标位置转化为屏幕空间
                followedScreen = Camera.main.WorldToScreenPoint(followed.transform.position);
                transform.position = followedScreen;
                transform.position = new Vector2(transform.position.x - offset.x, offset.y);
            }

        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(1f);
            followedScreen = Camera.main.WorldToScreenPoint(followed.transform.position);
            offset.x = followedScreen.x - transform.position.x;
            offset.z = followedScreen.z - transform.position.z;
            offset.y = transform.position.y;
            isRun = true;
        }

    }
}
