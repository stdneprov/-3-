using UnityEngine;
using Abstractions;
using Effects.Runtime;
using System.Collections.Generic;

namespace Characters
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Animator))]
    public class Human : MonoBehaviour, IEffectTarget
    {
        public float walkSpeed = 10f;
        public float runSpeed = 20f;
        public float jumpForce = 50f;
        public bool magicAvailable = true;

        public Rigidbody rb;
        protected Animator animator;
        protected Transform fistPoint;
        protected int enemyLayer;
        protected int health = 100;
        public int fistPower = 25;
        protected bool isAlive = true;
        protected int magicPoints = 0;
        protected List<IEffectInstance> temporaryEffects = new();
        protected List<IEffectInstance> permanentEffects = new();
        protected List<float> permanentEffectTimers = new();
        protected List<int> permanentEffectApplyCount = new();
        protected List<float> temporaryEffectTimers = new();
        


        public EffectGraph punchEffectGraph;

        protected void InitFist()
        {
            if (fistPoint == null)
                fistPoint = transform.Find("Armature/Hip/LowerSpine/Chest/ShoulderConnector.L/Shoulder.L/UpperArm.L/LowerArm.L/Hand.L/Hand.L_end/FistPoint.L");
        }

        public int GetEnemyLayer()
        {
            return enemyLayer;
        }

        public void Punch()
        {
            Collider[] hits = Physics.OverlapSphere(fistPoint.transform.position, 0.2f, 1 << enemyLayer);
            foreach (Collider hit in hits)
            {
                ApplyDamage(hit, (ApplyTemporaryEffects() as Human).punchEffectGraph as IEffectGraph);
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

        public void AddHealth(int points)
        {
            health += points;
        }

        public void AddMagicPoints(int points)
        {
            if (points < 0)
                magicPoints += points;

        }

        public virtual void Death()
        {
            gameObject.SetActive(false);
        }

        public IEffectTarget Clone()
        {
            return (IEffectTarget)this.MemberwiseClone();
        }

        public void ChangeHealth(int value)
        {
            health += value;
            if (value < 0)
            {
                animator.SetTrigger("Hurt");
            }

            if (health <= 0)
            {
                Death();
                isAlive = false;
            }
        }

        public void ChangeMagicPoints(int value)
        {
            magicPoints += value;
        }

        public void ChangeSpeed(float value)
        {
            walkSpeed *= value;
            runSpeed *= value;
        }

        public void ChangeJump(float value)
        {
            jumpForce *= value;
        }

        protected virtual IEffectTarget ApplyTemporaryEffects()
        {
            IEffectTarget targetCopy = (this as IEffectTarget).Clone();
            foreach (var effect in temporaryEffects)
            {
                if (effect != null)
                {
                    targetCopy = effect.GetEffect().CreateEffect().Apply(targetCopy, effect.GetEffect());
                }
            }

            return targetCopy;
        }

        protected virtual void RemoveExpiredEffects(float deltaTime)
        {
            List<int> indexesToRemove = new();
            for (int i = 0; i < temporaryEffects.Count; ++i)
            {
                if (temporaryEffects[i] == null)
                {
                    indexesToRemove.Add(i);
                    continue;
                }

                temporaryEffectTimers[i] += deltaTime;

                if (temporaryEffects[i].GetDuration() <= temporaryEffectTimers[i])
                {
                    indexesToRemove.Add(i);
                }
            }

            foreach (var index in indexesToRemove)
            {
                temporaryEffects.RemoveAt(index);
                temporaryEffectTimers.RemoveAt(index);
            }
        }

        protected virtual void ApplyPermanentEffects(float deltaTime)
        {
            List<int> indexesToRemove = new();
            for (int i = 0; i < permanentEffects.Count; ++i)
            {
                if (permanentEffects[i] == null)
                {
                    indexesToRemove.Add(i);
                    continue;
                }

                permanentEffectTimers[i] += deltaTime;

                if (permanentEffects[i].GetDuration() <= permanentEffectTimers[i])
                {
                    indexesToRemove.Add(i);
                }

                if (permanentEffects[i].GetPeriod() <= 0.0f)
                {
                    permanentEffects[i].GetEffect().CreateEffect().Apply(this as IEffectTarget, permanentEffects[i].GetEffect());
                    permanentEffectApplyCount[i]++;
                } else {
                    while ((int)(permanentEffectTimers[i] / permanentEffects[i].GetPeriod()) < permanentEffectApplyCount[i])
                    {
                        permanentEffects[i].GetEffect().CreateEffect().Apply(this as IEffectTarget, permanentEffects[i].GetEffect());
                        permanentEffectApplyCount[i]++;
                    }
                }

                

                if (permanentEffectTimers[i] < 0.0f)
                {
                    permanentEffectTimers[i] = 0.0f;
                }
            }

            foreach (var index in indexesToRemove)
            {
                permanentEffects.RemoveAt(index);
                permanentEffectTimers.RemoveAt(index);
                permanentEffectApplyCount.RemoveAt(index);
            }
        }

        public float GetWalkSpeed()
        {
            return (ApplyTemporaryEffects() as Human).walkSpeed;
        }

        public float GetRunSpeed()
        {
            return (ApplyTemporaryEffects() as Human).runSpeed;
        }

        public float GetJumpForce()
        {
            return (ApplyTemporaryEffects() as Human).jumpForce;
        }

        public void AddTemporaryEffect(IEffectInstance effect)
        {
            temporaryEffects.Add(effect);
            temporaryEffectTimers.Add(0.0f);
        }

        public void AddPermanentEffect(IEffectInstance effect)
        {
            permanentEffects.Add(effect);
            permanentEffectTimers.Add(0.0f);
            permanentEffectApplyCount.Add(0);
        }

        public Transform GetTransform()
        {
            return transform;
        }

        public void ChangePunchEffect(IEffectGraph effect)
        {
            punchEffectGraph = effect as EffectGraph;
        }

        public bool IsAlive => isAlive;
    }
}