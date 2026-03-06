using Fox.Controller;
using UnityEngine;
using UnityEngine.UI;

namespace Fox.UI
{
    public class ShowPower : MonoBehaviour
    {
        [SerializeField]
        public Image progressCircle; // 体力条
        public PlayerController showPowerObject; // 体力控制对象
        private float currentTired; // 当前体力
        private Image changeColor; // 体力条的颜色

        private void Start()
        {
            // 获取当前 UI 组件的 Image
            changeColor = this.GetComponent<Image>();

            // 获取初始体力值
            currentTired = showPowerObject.currentStamina;

            // 确保初始时根据体力值设置体力条颜色
            ToChangeColor();
        }

        private void FixedUpdate()
        {
            ToChange();
        }

        void ToChange()
        {
            // 更新当前体力
            currentTired = showPowerObject.currentStamina;

            // 变化体力条的颜色和进度条
            ToChangeColor();
            progressCircle.fillAmount = currentTired / showPowerObject.maxStamina;
        }

        // 根据体力条不同值，像是不同颜色提示玩家体力耗尽
        void ToChangeColor()
        {
            float fillAmount = currentTired / showPowerObject.maxStamina;

            if (fillAmount > 2f / 3f)
            {
                // 体力大于三分之二时，保持绿色
                changeColor.color = Color.green;
            }
            else if (fillAmount > 1f / 3f)
            {
                // 体力在三分之一到三分之二之间时，颜色从绿色渐变到黄色
                float lerpValue = Mathf.InverseLerp(1f / 3f, 2f / 3f, fillAmount);
                changeColor.color = Color.Lerp(Color.yellow, Color.green, lerpValue);
            }
            else
            {
                // 体力小于三分之一时，颜色从黄色渐变到红色
                float lerpValue = Mathf.InverseLerp(0f, 1f / 3f, fillAmount);
                changeColor.color = Color.Lerp(Color.red, Color.yellow, lerpValue);
            }
        }
    }
}
