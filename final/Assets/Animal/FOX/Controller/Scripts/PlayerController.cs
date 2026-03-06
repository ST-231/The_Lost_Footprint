using B.Control;
using R.Control;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.UIElements;


namespace Fox.Controller
{
    [DefaultExecutionOrder(-1)]
    public class PlayerController : MonoBehaviour
    {
        #region Class Variables类变量
        [Header("组件")]
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Camera _playerCamera;
        public float RotationMismatch { get; private set; } = 0f;
        public bool IsRotatingToTarget { get; private set; } = false;

        [Header("基础移动")]
        public float runAcceleration = 0.25f;
        public float runSpeed = 4f;
        public float sprintAcceleration = 0.5f;
        public float sprintSpeed = 7f;
        public float inAirAcceleration = 0.15f;
        public float drag = 0.1f;
        public float gravity = 25f;
        public float jumpSpeed = 1.0f;
        public float movingThreshold = 0.01f;

        [Header("动画")]
        public float playerModelRotationSpeed = 10f;
        public float rotateToTargetTime = 0.25f;

        [Header("相机设置")]
        public float lookSenseH = 0.1f;
        public float lookSenseV = 0.1f;
        public float lookLimitV = 89f;

        [Header("环境细节")]
        [SerializeField] private LayerMask _groundLayers;

        [Header("体力值设置")]
        public float maxStamina = 100f;  // 最大体力值
        public float currentStamina;     // 当前体力值
        public float staminaDrainRateRunning = 5f;  // 跑步消耗体力的速率
        public float staminaDrainRateBaby = 3f;  // 叼着宝宝消耗体力的速率
        public float staminaDrainRateJumping = 10f;  // 跳跃消耗体力的速率
        public float staminaRegenRate = 5f; // 停止不动时恢复体力的速率
        public float staminaRecoveryDelay = 1f;  // 停止一定时间后才开始恢复体力
        public float minStaminaToRunJump = 5f;           // 最低体力限制，低于此值无法跑步

        [Header("对象显示")]
        public GameObject Show;//体力条
        public GameObject heldItem = null; // 当前持有的物体
        public Transform jawBone; // 在Inspector中设置JAW骨骼

        private PlayerLocomotionInput _playerLocomotionInput;
        private PlayerState _playerState;
        private PlayerValue _playerValue;

        private Vector2 _cameraRotation = Vector2.zero;
        private Vector2 _playerTargetRotation = Vector2.zero;

        private bool _jumpedLastFrame = false;
        private bool _isRotationClockwise = false;
        private float _rotationToTargetTimer = 0f;
        private float _verticalVelocity = 0f;
        private float _antiBump;
        private float _stepOffset;
        private float lastMovementTime;  // 记录最后一次移动的时间
        private float attackCooldown = 1.2f; // 冷却时间
        private float lastAttackTime = -1f; // 上次攻击的时间
        private float _mouseInputCumulative = 0f; // 累计鼠标输入量
        private const float MouseInputTriggerThreshold = 15f; // 累计触发旋转的阈值
        private bool isHoldingBaby = false; // 是否正在持有 Baby
        private float healthDrainTimer = 0f; // 计时器，用于逐渐减少体力
        public bool isDead = false; // 玩家是否死亡

        private PlayerMovementState _lastMovementState = PlayerMovementState.Falling;
        #endregion

        #region Startup
        private void Awake()
        {
            _playerLocomotionInput = GetComponent<PlayerLocomotionInput>();
            _playerState = GetComponent<PlayerState>();

            _antiBump = sprintSpeed;
            _stepOffset = _characterController.stepOffset;

            currentStamina = maxStamina;  // 初始化体力值
            lastMovementTime = Time.time; // 初始为游戏开始时间

        }
        #endregion

        #region Update Logic
        private void Update()
        {
            ShowPowerUI();
            if (isHoldingBaby)
            {
                healthDrainTimer += Time.deltaTime;
                if (healthDrainTimer >= 1f) // 每秒减少体力
                {
                    currentStamina =  Mathf.Clamp(currentStamina - staminaDrainRateBaby * Time.deltaTime, 0f, maxStamina);
                }
            }

            // 按下 I 键，触发拾取或放下逻辑
            if (Input.GetKeyDown(KeyCode.I))
            {
                if (heldItem == null)
                {
                    Pickup();
                }
                else
                {
                    Drop();
                }
            }
            if (Input.GetMouseButtonDown(0) && Time.time - lastAttackTime >= attackCooldown)
            {
                currentStamina -= 3f; // 消耗3点体力
                Attack();
                lastAttackTime = Time.time;
            }
            //HandleEnergy();
            UpdateMovementState();
            HandleVerticalMovement();
            HandleLateralMovement();
            HandleStamina();
        }

        private void DisableInput()
        {
            // 禁用玩家的移动控制
            _playerLocomotionInput.enabled = false;
        }

        void ShowPowerUI() // UI显示逻辑
        {
            // 判断当前体力是否不等于最大体力值
            if (currentStamina != maxStamina)
            {
                Show.SetActive(true); // 显示体力条
            }
            else
            {
                Show.SetActive(false); // 隐藏体力条
            }
        }

        private void OnDrawGizmos()
        {
            Vector3 rayOrigin = transform.position + Vector3.up * 0.1f; // 在当前位置基础上向上偏移 0.1f
            // 确保脚本挂载的物体存在
            if (transform != null)
            {
                // 设置 Gizmo 的颜色
                Gizmos.color = Color.red;

                // 绘制射线，从当前位置沿着前方方向发射
                Gizmos.DrawRay(rayOrigin, transform.forward * 5);
            }
        }

        private void Pickup()
        {
            Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;
            RaycastHit hit;
            if (Physics.Raycast(rayOrigin, transform.forward, out hit, 0.8f))
            {
                // 调用物体的被拾取
                if (hit.collider.tag == "Pickable" || hit.collider.tag == "Food" || hit.collider.tag == "Branch")
                {
                    heldItem = hit.collider.gameObject; // 设置当前持有的物体
                    hit.collider.GetComponent<PickObject>().OnPickup(jawBone);
                }
                else if(hit.collider.tag == "Baby")
                {
                    heldItem = hit.collider.gameObject; // 设置当前持有的物体
                    hit.collider.GetComponent<PickBaby>().OnPickup(jawBone);
                    isHoldingBaby = true; // 标记玩家正在持有 Baby
                }
            }
        }

        private void Drop()
        {
            if (heldItem != null) // 检查是否正在拿着某物体
            {
                // 获取物体的 PickObject 脚本
                if (heldItem.tag == "Pickable" || heldItem.tag == "Food" || heldItem.tag == "Branch")
                {
                    PickObject pickObject = heldItem.GetComponent<PickObject>();
                    pickObject.OnDrop(); // 调用物体的 OnDrop 方法
                    heldItem = null; // 清空当前持有物体
                }
                else if (heldItem.tag == "Baby")
                {
                    PickBaby pickObject = heldItem.GetComponent<PickBaby>();
                    isHoldingBaby = false; // 放下 Baby 后停止体力减少
                    pickObject.OnDrop();
                    heldItem = null; // 清空当前持有物体
                }
                else
                {
                    Debug.LogWarning("当前持有物体没有 PickObject 组件！");
                }
            }
            else
            {
                Debug.LogWarning("没有物体可以放下！");
            }
        }


        private void Attack()
        {
            // 获取角色的位置
            Vector3 playerPosition = transform.position;

            // 查找所有敌人（可通过标签过滤）
            Collider[] enemiesInRange = Physics.OverlapSphere(playerPosition, 10f);  // 10f 为攻击范围

            foreach (var enemy in enemiesInRange)
            {
                if (enemy.CompareTag("Bear"))
                {
                    // 计算敌人与角色之间的距离
                    float distanceToBear = Vector3.Distance(playerPosition, enemy.transform.position);

                    // 如果距离小于攻击范围，则攻击
                    if (distanceToBear <= 10f)
                    {
                        enemy.GetComponent<Bear>().TakeDamage(100);
                    }
                }
                else if (enemy.CompareTag("Rabbit"))
                {
                    float distanceToRabbit = Vector3.Distance(playerPosition, enemy.transform.position);
                    if (distanceToRabbit <= 10f)
                    {
                        enemy.GetComponent<Rabbit>().TakeDamage(100);
                    }
                }
            }
        }


        private void UpdateMovementState()//移动状态更新
        {

            _lastMovementState = _playerState.CurrentPlayerMovementState;

            bool isMovementInput = _playerLocomotionInput.MovementInput != Vector2.zero;    // 是否有输入
            bool isMovingLaterally = IsMovingLaterally();                                   // 是否有横向运动
            bool isSprinting = _playerLocomotionInput.SprintToggledOn && isMovingLaterally && _playerLocomotionInput.MovementInput.y > 0; // 只有在前进时才允许冲刺
            bool isGrounded = IsGrounded();

            PlayerMovementState lateralState = isSprinting ? PlayerMovementState.Sprinting :
                                                   isMovingLaterally || isMovementInput ? PlayerMovementState.Running : PlayerMovementState.Idling;

            _playerState.SetPlayerMovementState(lateralState);

            // 控制空中状态
            if ((!isGrounded || _jumpedLastFrame) && _characterController.velocity.y > 0f)
            {
                _playerState.SetPlayerMovementState(PlayerMovementState.Jumping);
                _jumpedLastFrame = false;
                _characterController.stepOffset = 0f;
            }
            else if ((!isGrounded || _jumpedLastFrame) && _characterController.velocity.y <= 0f)
            {
                _playerState.SetPlayerMovementState(PlayerMovementState.Falling);
                _jumpedLastFrame = false;
                _characterController.stepOffset = 0f;
            }
            else
            {
                _characterController.stepOffset = _stepOffset;
            }
        }

        private void HandleStamina()//体力值处理
        {
            bool isSprinting = _playerState.CurrentPlayerMovementState == PlayerMovementState.Sprinting;
            bool isJumping = _playerState.CurrentPlayerMovementState == PlayerMovementState.Jumping;

            // 跑步消耗体力
            if (isSprinting && currentStamina > 0)
            {
                currentStamina -= staminaDrainRateRunning * Time.deltaTime;  // 按时间消耗体力
                lastMovementTime = Time.time;  // 更新最后一次移动时间
            }
            // 跳跃消耗体力
            else if (isJumping && currentStamina > 0)
            {
                currentStamina -= staminaDrainRateJumping * Time.deltaTime;
                lastMovementTime = Time.time;  // 更新最后一次移动时间
            }
            // 停止不动时恢复体力
            else if (currentStamina < maxStamina)
            {
                // 停止移动一定时间后恢复体力
                if (Time.time - lastMovementTime >= staminaRecoveryDelay && !isHoldingBaby)
                {
                    currentStamina += staminaRegenRate * Time.deltaTime;
                }
            }

            // 确保体力值在最大值和最小值之间
            currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);


        }


        private void HandleVerticalMovement()//水平方向跳跃下落处理
        {
            bool isGrounded = _playerState.InGroundedState();

            // 检查是否在地面上并调整垂直速度
            if (isGrounded)
            {
                _verticalVelocity = -_antiBump; // 降低反弹
            }
            else
            {
                _verticalVelocity -= gravity * Time.deltaTime;
            }

            // 如果体力小于 5，则禁止跳跃
            if (_playerLocomotionInput.JumpPressed && isGrounded && currentStamina >= 5f)
            {
                Vector2 movementInput = _playerLocomotionInput.MovementInput;
                bool isMovingForwardOrIdle = movementInput.y >= 0; // 只允许前进或原地跳跃

                if (isMovingForwardOrIdle)
                {
                    _verticalVelocity = Mathf.Sqrt(jumpSpeed * 3 * gravity);  // 跳跃的速度
                    _jumpedLastFrame = true;
                }
            }

            // 确保玩家在地面时的垂直速度被正确处理
            if (_playerState.IsStateGroundedState(_lastMovementState) && isGrounded)
            {
                _verticalVelocity += _antiBump;
            }
        }


        private void HandleLateralMovement()//奔跑走路状态处理
        {
            // 获取当前是否在奔跑状态
            bool isSprinting = _playerState.CurrentPlayerMovementState == PlayerMovementState.Sprinting;
            bool isGrounded = _playerState.InGroundedState();

            // 体力为零时，强制进入走路状态
            if (currentStamina <= 0f)
            {
                isSprinting = false;  // 禁用冲刺
                _playerState.SetPlayerMovementState(PlayerMovementState.Running);  // 强制进入走路状态
            }
            // 体力值低于 5 时，禁止冲刺
            else if (currentStamina < minStaminaToRunJump)
            {
                isSprinting = false;  // 禁用冲刺
            }
            else
            {
                // 正常情况下，根据输入是否按下 shift 来决定是否冲刺
                isSprinting = _playerLocomotionInput.SprintToggledOn && IsMovingLaterally() && _playerLocomotionInput.MovementInput.y > 0;
            }

            // 根据状态决定加速度和速度
            float lateralAcceleration = !isGrounded ? inAirAcceleration :
                                        isSprinting ? sprintAcceleration : runAcceleration;
            float clampLateralMagnitude = !isGrounded ? sprintSpeed :
                                         isSprinting ? sprintSpeed : runSpeed;

            // 体力值低于 5 时，强制使用走路速度
            if (currentStamina < minStaminaToRunJump)
            {
                clampLateralMagnitude = runSpeed;  // 强制走路速度
            }

            Vector3 cameraForwardXZ = new Vector3(_playerCamera.transform.forward.x, 0f, _playerCamera.transform.forward.z).normalized;
            Vector3 cameraRightXZ = new Vector3(_playerCamera.transform.right.x, 0f, _playerCamera.transform.right.z).normalized;
            Vector3 movementDirection = cameraRightXZ * _playerLocomotionInput.MovementInput.x + cameraForwardXZ * _playerLocomotionInput.MovementInput.y;

            Vector3 movementDelta = movementDirection * lateralAcceleration;
            Vector3 newVelocity = _characterController.velocity + movementDelta;

            // 添加阻力
            Vector3 currentDrag = newVelocity.normalized * drag;
            newVelocity = (newVelocity.magnitude > drag * Time.deltaTime) ? newVelocity - currentDrag : Vector3.zero;
            newVelocity = Vector3.ClampMagnitude(new Vector3(newVelocity.x, 0f, newVelocity.z), clampLateralMagnitude);
            newVelocity.y += _verticalVelocity;
            newVelocity = !isGrounded ? HandleSteepWalls(newVelocity) : newVelocity;

            _characterController.Move(newVelocity * Time.deltaTime);
        }

        private Vector3 HandleSteepWalls(Vector3 velocity)//墙壁处理（防止卡在斜坡上）
        {
            Vector3 normal = CharacterControllerUtils.GetNormalWithSphereCast(_characterController, _groundLayers);
            float angle = Vector3.Angle(normal, Vector3.up);
            bool validAngle = angle <= _characterController.slopeLimit;

            if (!validAngle && _verticalVelocity < 0f)
                velocity = Vector3.ProjectOnPlane(velocity, normal);

            return velocity;
        }
        #endregion

        #region Late Update Logic
        private void LateUpdate()
        {
            UpdateCameraRotation();
        }

        private void UpdateCameraRotation()
        {
            _cameraRotation.x += lookSenseH * _playerLocomotionInput.LookInput.x;
            _cameraRotation.y = Mathf.Clamp(_cameraRotation.y - lookSenseV * _playerLocomotionInput.LookInput.y, -lookLimitV, lookLimitV);

            _playerTargetRotation.x += transform.eulerAngles.x + lookSenseH * _playerLocomotionInput.LookInput.x;

            float rotationTolerance = 90f;
            bool isIdling = _playerState.CurrentPlayerMovementState == PlayerMovementState.Idling;
            IsRotatingToTarget = _rotationToTargetTimer > 0;

            // 如果角色不是处于静止状态，则进行旋转
            if (!isIdling)
            {
                RotationPlayerToTarget();
            }
            // 如果旋转的偏差不在容差范围内，或者启用了旋转到目标，则进行旋转
            else if (Mathf.Abs(RotationMismatch) > rotationTolerance || IsRotatingToTarget)
            {
                UpdateIdleRotation(rotationTolerance);
            }

            _playerCamera.transform.rotation = Quaternion.Euler(_cameraRotation.y, _cameraRotation.x, 0f);

            //获得玩家和相机间的角度
            Vector3 camForwardProjectedXZ = new Vector3(_playerCamera.transform.forward.x, 0f, _playerCamera.transform.forward.z).normalized;
            Vector3 crossProduct = Vector3.Cross(transform.forward, camForwardProjectedXZ);
            float sign = Mathf.Sign(Vector3.Dot(crossProduct, transform.up));
            RotationMismatch = sign * Vector3.Angle(transform.forward, camForwardProjectedXZ);
        }

        private void UpdateIdleRotation(float rotationTolerance)
        {
            float mouseInputSpeed = Mathf.Abs(_playerLocomotionInput.LookInput.x); // 鼠标输入速率

            // 累计鼠标输入量
            _mouseInputCumulative += mouseInputSpeed;

            if (Mathf.Abs(RotationMismatch) > rotationTolerance || _mouseInputCumulative > MouseInputTriggerThreshold)
            {
                _rotationToTargetTimer = rotateToTargetTime;
                _isRotationClockwise = RotationMismatch > rotationTolerance;
                _mouseInputCumulative = 0f; // 触发后清零
            }
            _rotationToTargetTimer -= Time.deltaTime;

            //// 旋转玩家
            //if (_isRotationClockwise && RotationMismatch < 0f ||
            //    !_isRotationClockwise && RotationMismatch > 0f)
            //{
            //    RotationPlayerToTarget();
            //}
        }


        private void RotationPlayerToTarget()
        {
            Quaternion targetRotationX = Quaternion.Euler(0f, _playerTargetRotation.x, 0f);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotationX, playerModelRotationSpeed * Time.deltaTime);
        }
        #endregion

        #region State Checks
        private bool IsMovingLaterally()// 检查角色是否在横向移动
        {
            Vector3 lateralVelocity = new Vector3(_characterController.velocity.x, 0f, _characterController.velocity.y);

            return lateralVelocity.magnitude > movingThreshold;
        }


        private bool IsGrounded()//判断是否在地面上
        {

            bool grounded = _playerState.InGroundedState() ? IsGroundedWhileGrounded() : IsGroundedWhileAirborne();

            return grounded;
        }

        private bool IsGroundedWhileGrounded()// 检查角色是否仍然站在地面上（已着陆时判断是否依然着陆）
        {
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - _characterController.radius, transform.position.z);

            bool grounded = Physics.CheckSphere(spherePosition, _characterController.radius, _groundLayers, QueryTriggerInteraction.Ignore);

            return grounded;
        }

        private bool IsGroundedWhileAirborne()// 检查角色是否从空中着陆（在空中时判断是否已经着陆）
        {
            Vector3 normal = CharacterControllerUtils.GetNormalWithSphereCast(_characterController, _groundLayers);
            float angle = Vector3.Angle(normal, Vector3.up);
            print(angle);
            bool validAngle = angle <= _characterController.slopeLimit;

            return _characterController.isGrounded && validAngle;
        }
        #endregion
    }

}