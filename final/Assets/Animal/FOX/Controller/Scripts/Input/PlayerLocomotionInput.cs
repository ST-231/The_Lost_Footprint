using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fox.Controller
{
    [DefaultExecutionOrder(-2)]
    public class PlayerLocomotionInput : MonoBehaviour, PlayerControls.IPlayerLocomotionMapActions
    {
        #region Class Variables 类变量
        [SerializeField] private bool holdToSprint = true;

        public bool SprintToggledOn { get; private set; }
        public Vector2 MovementInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool JumpPressed { get; private set; }

        private PlayerValue _playerValue; // 引用 PlayerValue 组件
        private bool _isDead = false; // 死亡状态标志
        private Vector3 _deathPosition; // 记录死亡时的坐标
        #endregion

        #region Startup

        private void Awake()
        {
            _playerValue = GetComponent<PlayerValue>(); // 获取 PlayerValue 组件
        }

        private void OnEnable()
        {
            if (PlayerInputManager.Instance?.PlayerControls == null)
            {
                return;
            }

            PlayerInputManager.Instance.PlayerControls.PlayerLocomotionMap.Enable();
            PlayerInputManager.Instance.PlayerControls.PlayerLocomotionMap.SetCallbacks(this);
        }

        private void OnDisable()
        {
            if (PlayerInputManager.Instance?.PlayerControls == null)
            {
                Debug.LogError("Player controls is not initialized - cannot disable");
                return;
            }

            PlayerInputManager.Instance.PlayerControls.PlayerLocomotionMap.Disable();
            PlayerInputManager.Instance.PlayerControls.PlayerLocomotionMap.RemoveCallbacks(this);
        }
        #endregion

        #region Late Update Logic
        private void LateUpdate()
        {
            JumpPressed = false;
        }
        #endregion

        #region Input Callbacks
        public void OnMovement(InputAction.CallbackContext context)
        {
            if (_isDead) return; // 如果玩家死亡，跳过移动输入
            MovementInput = context.ReadValue<Vector2>();
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            if (_isDead) return; // 如果玩家死亡，跳过视角输入
            LookInput = context.ReadValue<Vector2>();
        }

        public void OnToggleSprint(InputAction.CallbackContext context)
        {
            if (_isDead) return; // 如果玩家死亡，跳过冲刺输入
            if (context.performed)
            {
                SprintToggledOn = holdToSprint || !SprintToggledOn;
            }
            else if (context.canceled)
            {
                SprintToggledOn = !holdToSprint && SprintToggledOn;
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (_isDead) return; // 如果玩家死亡，跳过跳跃输入
            if (!context.performed)
                return;

            JumpPressed = true;
        }
        #endregion

        #region Update Logic
        private void Update()
        {
            if (_playerValue != null && _playerValue.CurrentHealth <= 1 && !_isDead)
            {
                // 当血量降到1时，强制清零速度，避免死亡时的惯性
                ClearVelocity();
            }

            if (_playerValue != null && _playerValue.CurrentHealth <= 0 && !_isDead)
            {
                _isDead = true; // 设置死亡标志
                _deathPosition = transform.position; // 记录死亡时的位置
                DisableInput(); // 禁用输入
                StopMovement(); // 停止移动并固定位置
            }
        }

        private void ClearVelocity()
        {
            // 直接清除速度，确保没有滑动
            MovementInput = Vector2.zero;
        }

        private void StopMovement()
        {
            // 直接将角色的位置固定在死亡时的位置
            transform.position = _deathPosition; // 固定死亡时的位置
        }

        private void DisableInput()
        {
            // 禁用所有输入
            PlayerInputManager.Instance.PlayerControls.PlayerLocomotionMap.Disable();
        }
        #endregion
    }
}
