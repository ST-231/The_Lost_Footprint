using Fox.Controller;
using UnityEngine;
using UnityEngine.UI;

namespace Fox.UI
{
    public class ShowEnergy : MonoBehaviour
    {
        [SerializeField]
        public Image NowEnergy; // 能量条
        public PlayerValue showPowerObject; // 体力控制对象
        private float currentEnergy; // 当前饥饿值

        private void Start()
        {

            // 获取初始饥饿值
            currentEnergy = showPowerObject.CurrentEnergy;
        }

        private void FixedUpdate()
        {
            ToChange();
        }

        void ToChange()
        {
            // 更新当前体力
            currentEnergy = showPowerObject.CurrentEnergy;
            currentEnergy = showPowerObject.CurrentEnergy;

            // 变化体力条的颜色和进度条

            NowEnergy.fillAmount = currentEnergy / showPowerObject.Energy;
        }

        
    }
}
