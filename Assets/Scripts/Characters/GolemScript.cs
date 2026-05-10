using UnityEngine;
using Abstractions;
using Effects.Runtime;

namespace Characters
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Animator))]
    public class GolemScript : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float walkSpeed = 2f;
        public float lookSpeed = 3f;
        public Rigidbody rb;
        private Animator animator;
        public Human owner;
        public float lifeCycle = 30f;
        public float timeOfLife = 0f;
        protected Transform fistPoint;
        protected int enemyLayer;
        public int fistPower = 75;
        public float searchRadius = 10f;
        Human targetEnemy;
        public EffectGraph punchEffectGraph;

        void Awake()
        {
            if (fistPoint == null)
                fistPoint = transform.Find("Armature/Hip/LowerSpine/Chest/ShoulderConnector.L/Shoulder.L/UpperArm.L/LowerArm.L/Hand.L/Hand.L_end/FistPoint.L");
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            enemyLayer = LayerMask.NameToLayer("Enemy");
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        public void Punch()
        {
            Collider[] hits = Physics.OverlapSphere(fistPoint.transform.position, 0.5f, 1 << enemyLayer);
            foreach (Collider hit in hits)
            {
                ApplyDamage(hit, punchEffectGraph as IEffectGraph);
            }

        }

        void ApplyDamage(Collider hit, IEffectGraph effect)
        {
            IEffectTarget enemy = hit.GetComponent<IEffectTarget>();
            if (enemy != null)
            {
                enemy.AddPermanentEffect(new EffectInstance(effect, 0.0f, 0.0f) as IEffectInstance);
            }
        }

        public void Initialize(Human _owner)
        {
            owner = _owner;
            timeOfLife = 0f;
        }

        void RotateToTarget(Transform target)
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0;

            if (direction.magnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, lookSpeed * Time.fixedDeltaTime));
            }
        }

        void SelectTarget()
        {
            Collider[] hits = Physics.OverlapSphere(owner.transform.position, searchRadius, 1 << enemyLayer);

            Human closestEnemy = null;
            float closestDistance = Mathf.Infinity;

            foreach (Collider hit in hits)
            {
                Human enemy = hit.GetComponent<Human>();
                float distance = Vector3.Distance(transform.position, hit.transform.position);


                if ((distance < closestDistance) && enemy.IsAlive)
                {
                    closestDistance = distance;
                    closestEnemy = enemy;
                }
            }

            targetEnemy = closestEnemy;

        }

        // Update is called once per frame
        void Update()
        {
            timeOfLife += Time.deltaTime;

            if (timeOfLife >= lifeCycle)
            {
                gameObject.SetActive(false);
            }

            if (targetEnemy != null)
            {
                if (targetEnemy.IsAlive)
                {
                    AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                    RotateToTarget(targetEnemy.transform);

                    if ((targetEnemy.transform.position - transform.position).magnitude > 1f)
                    {
                        rb.linearVelocity = transform.forward * walkSpeed + Vector3.up * rb.linearVelocity.y;
                        animator.SetFloat("Speed", walkSpeed);
                    }
                    else if ((targetEnemy.transform.position - transform.position).magnitude < 0.2f)
                    {
                        rb.linearVelocity = transform.forward * -walkSpeed + Vector3.up * rb.linearVelocity.y;
                        animator.SetFloat("Speed", -walkSpeed);
                    }
                    else
                    {
                        animator.SetFloat("Speed", 0);
                        if (!stateInfo.IsName("Armature|PunchAction"))
                        {
                            animator.SetTrigger("Attack");
                        }
                    }
                }
                else
                {
                    targetEnemy = null;
                }
            }
            if (targetEnemy == null)
            {
                SelectTarget();
                if (targetEnemy == null)
                {
                    RotateToTarget(owner.transform);
                    if ((owner.transform.position - transform.position).magnitude > 2f)
                    {
                        rb.linearVelocity = transform.forward * walkSpeed + Vector3.up * rb.linearVelocity.y;
                        animator.SetFloat("Speed", walkSpeed);

                    }
                    else if ((owner.transform.position - transform.position).magnitude < 1f)
                    {
                        rb.linearVelocity = transform.forward * -walkSpeed + Vector3.up * rb.linearVelocity.y;
                        animator.SetFloat("Speed", -walkSpeed);
                    }
                    else
                    {
                        animator.SetFloat("Speed", 0);
                    }
                }
            }



        }
    }
}