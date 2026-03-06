using Fox.Controller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace E
{
    public class Enemy : MonoBehaviour
    {
        private Animator animator;
        [Header("敌人属性")]
        public float maxHealth = 200;
        public float currentHealth = 200;
        private PlayerController fox;

        // Start is called before the first frame update
        void Start()
        {
            animator = GetComponent<Animator>();
            fox = GameObject.Find("FOX-3").GetComponent<PlayerController>();
        }

        // Update is called once per frame
        void Update()
        {

        }
        //敌人受到伤害
        public void TakeDamage(float attackValue)
        {
            currentHealth -= attackValue;
            if(currentHealth <= 0)
            {
                animator.SetBool("Die",true);
            }
        }
    }
}
