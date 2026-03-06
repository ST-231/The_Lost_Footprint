using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Fox.Controller
{
    public class PlayerAnimation : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private float locomotionBlendSpeed = 0.02f;
        [SerializeField] private float tiredWeightThreshold = 5.0f; // 体力低于该值时，疲劳层权重为最大
        [SerializeField] private float tiredWeightScale = 6.0f; // 控制权重的平滑范围

        private PlayerLocomotionInput _playerLocomotionInput;
        private PlayerState _playerState;
        private PlayerController _playerController;
        private PlayerActionsInput _playerActionsInput;
        private PlayerValue _playerValue;

        //位置
        private static int inputXHash = Animator.StringToHash("inputX");
        private static int inputYHash = Animator.StringToHash("inputY");
        private static int inputMagnitudeHash = Animator.StringToHash("inputMagnitude");
        private static int isIdlingHash = Animator.StringToHash("isIdling");
        private static int isGroundedHash = Animator.StringToHash("isGrounded");
        private static int isFallingHash = Animator.StringToHash("isFalling");
        private static int isJumpingHash = Animator.StringToHash("isJumping");
        private static int isRotatingToTargetHash = Animator.StringToHash("isRotatingToTarget");
        private static int rotationMismatchHash = Animator.StringToHash("rotationMismatch");
        //动作
        private static int isEatingHash = Animator.StringToHash("isEating");
        private static int isDrinkingHash = Animator.StringToHash("isDrinking");
        private static int isSleepingHash = Animator.StringToHash("isSleeping");
        private static int isBitingHash = Animator.StringToHash("isBiting");
        private static int isSmellingHash = Animator.StringToHash("isSmelling");
        private static int isPickingHash = Animator.StringToHash("isPicking");
        private static int isPlayingActionHash = Animator.StringToHash("isPlayingAction");
        private int[] actionHashes;

        private Vector3 _currentBlendInput = Vector3.zero;
        private int tiredLayerIndex; // 疲劳动画层索引

        private void Awake()
        {
            _playerLocomotionInput = GetComponent<PlayerLocomotionInput>();
            _playerState = GetComponent<PlayerState>();
            _playerController = GetComponent<PlayerController>();
            _playerActionsInput = GetComponent<PlayerActionsInput>();
            _playerValue = GetComponent<PlayerValue>(); // 获取 PlayerValue 组件

            actionHashes = new int[] { isEatingHash, isDrinkingHash, isSleepingHash, isBitingHash, isSmellingHash, isPickingHash };
        }

        private void Start()
        {
            // 获取疲劳动画层的索引
            tiredLayerIndex = _animator.GetLayerIndex("State");
        }

        private void Update()
        {
            UpdateAnimationState();
            UpdateTiredLayerWeight();
            HandleDeathAnimation();
        }

        private void UpdateAnimationState()
        {
            bool isIdling = _playerState.CurrentPlayerMovementState == PlayerMovementState.Idling;
            bool isRunning = _playerState.CurrentPlayerMovementState == PlayerMovementState.Running;
            bool isSprinting = _playerState.CurrentPlayerMovementState == PlayerMovementState.Sprinting;
            bool isJumping = _playerState.CurrentPlayerMovementState == PlayerMovementState.Jumping;
            bool isFalling = _playerState.CurrentPlayerMovementState == PlayerMovementState.Falling;
            bool isGrounded = _playerState.InGroundedState();
            bool isPlayingAction = actionHashes.Any(hash => _animator.GetBool(hash));

            Vector2 inputTarget = isSprinting ? _playerLocomotionInput.MovementInput * 1.5f : _playerLocomotionInput.MovementInput;
            _currentBlendInput = Vector3.Lerp(_currentBlendInput, inputTarget, locomotionBlendSpeed * Time.deltaTime);

            _animator.SetBool(isGroundedHash, isGrounded);
            _animator.SetBool(isIdlingHash, isIdling);
            _animator.SetBool(isFallingHash, isFalling);
            _animator.SetBool(isJumpingHash, isJumping);
            _animator.SetBool(isRotatingToTargetHash, _playerController.IsRotatingToTarget);
            _animator.SetBool(isEatingHash, _playerActionsInput.EatPressed);
            _animator.SetBool(isDrinkingHash, _playerActionsInput.DrinkPressed);
            _animator.SetBool(isBitingHash, _playerActionsInput.AttackPressed);
            _animator.SetBool(isSmellingHash, _playerActionsInput.SmellPressed);
            _animator.SetBool(isSleepingHash, _playerActionsInput.SleepPressed);
            _animator.SetBool(isPickingHash, _playerActionsInput.PickPressed);
            _animator.SetBool(isPlayingActionHash, isPlayingAction);

            _animator.SetFloat(inputXHash, _currentBlendInput.x);
            _animator.SetFloat(inputYHash, _currentBlendInput.y);
            _animator.SetFloat(inputMagnitudeHash, _currentBlendInput.magnitude);
            _animator.SetFloat(rotationMismatchHash, _playerController.RotationMismatch);
        }

        private void HandleDeathAnimation()
        {
            if (_playerValue.CurrentHealth <= 0) // 如果血量为零，触发死亡动画
            {
                // 禁用所有动画层，除了死亡动画
                _animator.SetBool(isIdlingHash, false);
                _animator.SetBool(isGroundedHash, false);
                _animator.SetBool(isFallingHash, false);
                _animator.SetBool(isJumpingHash, false);
                _animator.SetBool(isEatingHash, false);
                _animator.SetBool(isDrinkingHash, false);
                _animator.SetBool(isBitingHash, false);
                _animator.SetBool(isSmellingHash, false);
                _animator.SetBool(isSleepingHash, false);
                _animator.SetBool(isPickingHash, false);

                // 设置死亡动画层的权重为最大
                _animator.SetLayerWeight(tiredLayerIndex, 0f);  // 禁用疲劳动画层
                _animator.SetLayerWeight(1, 0f);  // 禁用其他图层

                // 启用死亡动画
                _animator.SetBool("isDead", true);  // 确保死亡动画播放
            }
        }

        private void UpdateTiredLayerWeight()
        {
            if (_playerController == null) return;

            // 获取当前体力值
            float stamina = _playerController.currentStamina;

            // 计算疲劳层的权重，体力越低权重越高
            float tiredWeight = Mathf.Clamp01(1 - (stamina / tiredWeightScale));

            // 如果体力低于阈值，权重直接设为最大
            if (stamina < tiredWeightThreshold)
            {
                tiredWeight = Mathf.Clamp01(1 - (stamina / tiredWeightScale)); ;
            }

            // 更新疲劳动画层的权重
            _animator.SetLayerWeight(tiredLayerIndex, tiredWeight);
        }
    }
}
