using UnityEngine;

namespace Characters
{
    public class EnemyController : Human
    {
        public float lookSpeed = 3f;
        public Human target;
        public GameObject pointPrefab;



        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            InitFist();
            if (target == null)
            {
                target = GameObject.Find("/player").GetComponent<Human>(); ;
            }
            enemyLayer = LayerMask.NameToLayer("Player");
            fistPower = 10;

        }

        void RotateToTarget()
        {
            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0;

            if (direction.magnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, lookSpeed * Time.fixedDeltaTime));
            }
        }

        bool IsPathBlocked()
        {
            if (target == null) return true;

            Vector3 direction = (target.transform.position - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, target.transform.position);


            float checkDist = Mathf.Min(distanceToTarget, 1f);

            RaycastHit hit;

            if (Physics.Raycast(transform.position + Vector3.up * 0.5f, direction, out hit, checkDist, ~((1 << enemyLayer) & (1 << LayerMask.NameToLayer("Collectable")))))
            {
                return true;
            }

            return false;
        }

        // Update is called once per frame
        void Update()
        {
            RemoveExpiredEffects(Time.deltaTime);
            ApplyPermanentEffects(Time.deltaTime);
            if (target.IsAlive)
            {
                RotateToTarget();

                if ((target.transform.position - transform.position).magnitude > 0.5f)
                {
                    if (!IsPathBlocked())
                    {
                        rb.linearVelocity = transform.forward * GetWalkSpeed() + Vector3.up * rb.linearVelocity.y;
                        animator.SetFloat("HorizontalSpeed", GetWalkSpeed());
                    }
                    else
                    {
                        animator.SetFloat("HorizontalSpeed", 0);
                    }

                }
                else
                {
                    AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                    rb.linearVelocity = Vector3.up * rb.linearVelocity.y;
                    animator.SetFloat("HorizontalSpeed", 0);
                    if (!stateInfo.IsName("Armature|PunchAction"))
                    {
                        animator.SetTrigger("Attack");
                    }
                }
            }



        }

        public override void Death()
        {
            base.Death();
            Instantiate(pointPrefab, transform.position + transform.up * 0.5f, transform.rotation, null);
        }
    }
}