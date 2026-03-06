using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fox.Controller
{

    [DefaultExecutionOrder(-2)]
    public class PlayerActionsInput : MonoBehaviour, PlayerControls.IPlayerActionMapActions
    {
        #region Class Variables 类变量

        private PlayerLocomotionInput _playerLocomotionInput;
        private PlayerState _playerState;
        private PlayerController _playerController; 
        public bool AttackPressed { get; private set; }
        public bool EatPressed { get; private set; }
        public bool DrinkPressed { get; private set; }
        public bool SleepPressed { get; private set; }
        public bool SmellPressed { get; private set; }
        public bool PickPressed { get; private set; }

        #endregion

        #region Startup

        private void Awake()
        {
            _playerLocomotionInput = GetComponent<PlayerLocomotionInput>();
            _playerState = GetComponent<PlayerState>();
            _playerController = GetComponent<PlayerController>();
        }
        private void OnEnable()
        {
            if (PlayerInputManager.Instance?.PlayerControls == null)
            {
                return;
            }

            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.Enable();
            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.SetCallbacks(this);
        }


        private void OnDisable()
        {
            if (PlayerInputManager.Instance?.PlayerControls == null)
            {
                Debug.LogError("Player controls is not initialized - cannot disable");
                return;
            }

            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.Disable();
            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.RemoveCallbacks(this);
        }


        #endregion

        #region Late Update Logic

        private void LateUpdate()
        {
            // 如果正在持有物品，则禁用所有按键操作
            if (_playerController.heldItem != null)
            {
                EatPressed = false;
                DrinkPressed = false;
                SmellPressed = false;
                SleepPressed = false;
            }
            // 否则，检查其他移动状态
            else if (_playerLocomotionInput.MovementInput != Vector2.zero ||
                     _playerState.CurrentPlayerMovementState == PlayerMovementState.Jumping ||
                     _playerState.CurrentPlayerMovementState == PlayerMovementState.Falling)
            {
                EatPressed = false;
                DrinkPressed = false;
                SmellPressed = false;
                SleepPressed = false;
                AttackPressed = false;
                PickPressed = false;
            }

        }
        public void SetAttackPressedFalse()
        {
            AttackPressed = false;
        }

        public void SetEatPressedFalse()
        {
            EatPressed = false;
        }

        public void SetDrinkPressedFalse()
        {
            DrinkPressed = false;
        }

        public void SetSleepPressedFalse()
        {
            SleepPressed = false;
        }
        public void SetSmellPressedFalse()
        {
            SmellPressed = false;
        }
        public void SetPickPressedFalse()
        {
            PickPressed = false;
        }
        #endregion

        #region Input Callbacks
        public void OnAttack(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            AttackPressed = true;
        }

        public void OnEat(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            EatPressed = true;
        }

        public void OnDrink(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            DrinkPressed = true;
        }

        public void OnSleep(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            SleepPressed = true;
        }

        public void OnSmell(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            SmellPressed = true;
        }

        public void OnPick(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            PickPressed = true;
        }

        #endregion
    }
}