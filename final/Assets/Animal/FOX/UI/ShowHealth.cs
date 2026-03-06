using Fox.Controller;
using UnityEngine;
using UnityEngine.UI;

namespace Fox.UI
{
    public class ShowHealth : MonoBehaviour
    {
        [SerializeField]
        public Image NowHealth;
        public PlayerValue showPowerObject;
        private float currentHealth;

        private void Start()
        {

            currentHealth = showPowerObject.CurrentHealth;
        }

        private void FixedUpdate()
        {
            ToChange();
        }

        void ToChange()
        {

            currentHealth = showPowerObject.CurrentHealth;


            NowHealth.fillAmount = currentHealth / showPowerObject.maxHealth;
        }

        
    }
}
