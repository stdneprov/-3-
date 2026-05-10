using UnityEngine;
using UnityEngine.InputSystem;
using Input;
using Spells.Runtime;
using Abstractions;
using NUnit.Framework;
using System.Collections.Generic;

namespace Characters
{
    public enum LoopState { NoLoop, Attack, Spell }

    public class PlayerController : Human
    {
        [Header("Mouse Rotation")]
        public float mouseSensitivity = 0.5f;  // Чувствительность мыши (для Mouse Delta)
        public bool invertMouseX = false;      // Инверсия оси X

        [Header("Camera")]
        public Transform cameraTransform;
        private PlayerControls inputControls;
        private Vector2 rawMoveInput;
        private bool isBoost = false;
        private float currentSpeed = 0f;
        private float sideSpeed = 0f;
        private float verticalSpeed = 0f;
        private bool isGrounded = false;
        private int jumpsLeft = 2;

        [Header("Golem")]
        public GameObject golemPrefab;
        private GameObject golem;
        private LoopState loopState = LoopState.NoLoop;
        private float loopCooldown = 5f;
        private float loopTimer = 0f;

        [Header("Cursor Settings")]
        public bool cursorLocked = true;

        [Header("Spells")]
        public Spell areaSpell;
        public Spell raySpell;
        public Spell selfSpell;
        private int spellMode = 0;
        List<string> spellNames = new List<string>
        {
            "area spell",
            "ray spell",
            "self spell",
            "summon"
        };

        void Awake()
        {

            enemyLayer = LayerMask.NameToLayer("Enemy");
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            InitFist();
            inputControls = new PlayerControls();

            inputControls.Player.Move.performed += ctx =>
            {
                rawMoveInput = ctx.ReadValue<Vector2>();
                if (isBoost && rawMoveInput.y > 0f)
                {
                    SetSpeed(GetRunSpeed() * rawMoveInput.y);
                    SetSideSpeed(GetRunSpeed() * rawMoveInput.x);
                }
                else if (!isBoost || rawMoveInput.y <= 0f || rawMoveInput.x != 0f)
                {
                    SetSpeed(GetWalkSpeed() * rawMoveInput.y);
                    SetSideSpeed(GetWalkSpeed() * rawMoveInput.x);
                }
            };
            inputControls.Player.Move.canceled += ctx =>
            {
                rawMoveInput = Vector2.zero;
                SetSpeed(0);
                SetSideSpeed(0);
            };

            inputControls.Player.Boost.performed += ctx =>
            {
                isBoost = true;
                if (rawMoveInput.magnitude > 0.01f && rawMoveInput.y > 0)
                {
                    SetSpeed(GetRunSpeed() * rawMoveInput.y);
                    SetSideSpeed(GetRunSpeed() * rawMoveInput.x);
                }
            };
            inputControls.Player.Boost.canceled += ctx =>
            {
                isBoost = false;
                if (rawMoveInput.magnitude > 0.01f)
                {
                    SetSpeed(GetWalkSpeed() * rawMoveInput.y);
                    SetSideSpeed(GetWalkSpeed() * rawMoveInput.x);
                }
            };

            //inputControls.Player.Rotate.performed += ctx => {
            //    Vector2 rotateInput = ctx.ReadValue<Vector2>();
            //    RotateCharacter(rotateInput.x);
            //};

            inputControls.Player.Jump.started += ctx =>
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if ((jumpsLeft > 0 || GetIsGrounded()) && !stateInfo.IsName("HumanM@MagicAttackOmni01 - Cast") && !stateInfo.IsName("Armature|PunchAction"))
                {
                    if (!GetIsGrounded())
                    {
                        jumpsLeft--;
                    }
                    animator.SetTrigger("Jump");
                }
            };

            inputControls.Player.Attack.performed += ctx =>
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (GetIsGrounded() && !stateInfo.IsName("HumanM@MagicAttackOmni01 - Cast") && !stateInfo.IsName("Armature|PunchAction"))
                {
                    loopState = LoopState.Attack;
                    loopCooldown = 1f;
                    PerformAttack();
                    loopTimer = 0f;
                }


            };

            inputControls.Player.Attack.canceled += ctx =>
            {
                loopState = LoopState.NoLoop;
            };

            inputControls.Player.Spell.performed += ctx =>
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (GetIsGrounded() && !stateInfo.IsName("HumanM@MagicAttackOmni01 - Cast") && !stateInfo.IsName("Armature|PunchAction"))
                {
                    loopState = LoopState.Spell;
                    loopCooldown = 5f;
                    loopTimer = 0f;
                    PerformSpell();
                }
            };

            inputControls.Player.ChangeSpell.performed += ctx =>
            {
                ChangeSpell();
            };

            inputControls.Player.Spell.canceled += ctx =>
            {
                loopState = LoopState.NoLoop;
            };

            inputControls.Player.Pause.started += ctx =>
            {
                UpdateCursorState();
            };
        }

        void OnEnable() => inputControls.Enable();
        void OnDisable() => inputControls.Disable();

        void Start()
        {
            UpdateCursorState();
        }
        public void PerformJump()
        {
            rb.AddForce(Vector3.up * GetJumpForce(), ForceMode.Force);
        }

        void Update()
        {
            RemoveExpiredEffects(Time.deltaTime);
            ApplyPermanentEffects(Time.deltaTime);
            Vector3 currentAngles = transform.eulerAngles;
            if (cameraTransform != null)
            {
                currentAngles.y = cameraTransform.eulerAngles.y;
                transform.eulerAngles = currentAngles;
            }
        }

        void PerformAttack()
        {
            animator.SetTrigger("Attack");
        }

        void PerformSpell()
        {
            animator.SetTrigger("Spell");
        }

        public void Spell()
        {
            if (spellMode == 0)
            {
                areaSpell.Cast(this as IEffectTarget);
            }
            else if (spellMode == 1)
            {
                raySpell.Cast(this as IEffectTarget);
            }
            else if (spellMode == 2)
            {
                selfSpell.Cast(this as IEffectTarget);
            }
            else if (spellMode == 3)
            {
                Summon();
            }
        }

        public void ChangeSpell()
        {
            spellMode++;
            spellMode %= 4;
        }

        public void Summon()
        {
            if (golem != null)
            {
                if (golem.activeSelf)
                {
                    golem.SetActive(false);
                }
                else
                {
                    golem.SetActive(true);
                    golem.transform.position = transform.position + transform.forward * 2f;
                    golem.transform.rotation = transform.rotation * Quaternion.Euler(0, 180, 0);
                    GolemScript golemScript = golem.GetComponent<GolemScript>();
                    if (golemScript != null)
                    {
                        golemScript.Initialize(this);
                    }
                }
            }
            else
            {
                golem = Instantiate(golemPrefab, transform.position + transform.forward * 2f, transform.rotation * Quaternion.Euler(0, 180, 0), null);
                GolemScript golemScript = golem.GetComponent<GolemScript>();
                if (golemScript != null)
                {
                    golemScript.Initialize(this);
                }

            }
        }

        void FixedUpdate()
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            loopTimer += Time.deltaTime;

            if (loopTimer >= loopCooldown)
            {
                if (!stateInfo.IsName("HumanM@MagicAttackOmni01 - Cast") && !stateInfo.IsName("Armature|PunchAction") && GetIsGrounded())
                {
                    if (loopState == LoopState.Attack)
                    {
                        PerformAttack();
                    }

                    if (loopState == LoopState.Spell)
                    {
                        PerformSpell();
                    }
                }

                loopTimer = 0f;

            }

            if (CheckGrounded() && !GetIsGrounded())
            {
                jumpsLeft = 1;
            }
            SetIsGrounded(CheckGrounded());



            SetVerticalSpeed(rb.linearVelocity.y);
            Vector3 moveDirection = new Vector3(rawMoveInput.x, 0f, rawMoveInput.y).normalized;


            if (moveDirection.magnitude > 0.01f && !stateInfo.IsName("HumanM@MagicAttackOmni01 - Cast") && !stateInfo.IsName("Armature|PunchAction"))
            {
                rb.linearVelocity = transform.forward * GetSpeed() + transform.right * GetSideSpeed() + Vector3.up * rb.linearVelocity.y;
            }
            else
            {
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            }
        }

        void RotateCharacter(float mouseX)
        {
            if (invertMouseX) mouseX *= -1f;
            if (Mathf.Abs(mouseX) < 0.01f) return;

            float rotation = mouseX * mouseSensitivity;
            transform.Rotate(0f, rotation, 0f, Space.World);
        }

        public void SetSpeed(float value)
        {
            animator.SetFloat("HorizontalSpeed", value);
            currentSpeed = value;
        }

        public void SetSideSpeed(float value)
        {
            animator.SetFloat("SideSpeed", value);
            sideSpeed = value;
        }

        public void SetVerticalSpeed(float value)
        {
            animator.SetFloat("VerticalSpeed", value);
            verticalSpeed = value;
        }

        public void SetIsGrounded(bool value)
        {
            animator.SetBool("IsGrounded", value);
            isGrounded = value;
        }

        bool CheckGrounded()
        {

            Collider[] hits = Physics.OverlapSphere(transform.position, 0.1f, 1);


            return hits.Length > 0;
        }

        void UpdateCursorState()
        {
            if (cursorLocked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            cursorLocked = !cursorLocked;
        }

        public float GetSpeed() => currentSpeed;
        public float GetSideSpeed() => sideSpeed;
        public float GetVerticalSpeed() => verticalSpeed;
        public bool GetIsGrounded() => isGrounded;


        void OnGUI()
        {
            const float width = 200f;
            const float height = 20f;
            const float padding = 10f;

            float x = padding;
            float y = padding;
            GUI.contentColor = Color.black;

            // ===== HEALTH =====
            GUI.Label(new Rect(x, y, width, height), $"Health: {health}");
            y += height;


            // ===== MANA =====
            GUI.Label(new Rect(x, y, width, height), $"Magic points: {magicPoints}");
            y += height;

            // ===== SPELL =====
            GUI.Label(
                new Rect(x, y, width, height),
                $"Spell: {spellNames[spellMode]}"
            );
        }
    }
}