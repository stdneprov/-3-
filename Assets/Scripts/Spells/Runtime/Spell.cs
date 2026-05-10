using Effects.Runtime;
using Abstractions;
using System.Collections.Generic;
using UnityEngine;

namespace Spells.Runtime
{
    [CreateAssetMenu(menuName = "Spells/Spell")]
    public class Spell : ScriptableObject
    {
        public SpellType type;
        [SerializeField] public List<EffectInstance> permanentEffects = new();
        [SerializeField] public List<EffectInstance> temporaryEffects = new();

        public float distance;
        public GameObject vfxPrefab;

        public void ApplyEffects(List<IEffectTarget> targets)
        {
            Debug.Log($"Found targets: {targets.Count}");
            foreach (var target in targets)
            {
                
                foreach (var effect in permanentEffects)
                {
                    target.AddPermanentEffect(effect as IEffectInstance);
                }

                foreach (var effect in temporaryEffects)
                {
                    target.AddTemporaryEffect(effect as IEffectInstance);
                }
            }
        }

        private List<IEffectTarget> CollectTargets(IEffectTarget caster)
        {
            var targets = new List<IEffectTarget>();

            switch (type)
            {
                case SpellType.SelfCast:
                    targets.Add(caster);
                    break;

                case SpellType.RayCast:
                    CollectRaycastTargets(caster, targets);
                    break;

                case SpellType.AreaCast:
                    CollectAreaTargets(caster, targets);
                    break;
            }

            return targets;
        }

        private void CollectRaycastTargets(
            IEffectTarget caster,
            List<IEffectTarget> targets)
        {
            Transform origin = caster.GetTransform();

            if (Physics.Raycast(
                origin.position + Vector3.up,
                origin.forward,
                out RaycastHit hit,
                distance,
                1 << caster.GetEnemyLayer()))
            {
                var target = hit.collider.GetComponent<IEffectTarget>();
                if (target != null)
                {
                    targets.Add(target);
                }
            }
        }

        private void CollectAreaTargets(
            IEffectTarget caster,
            List<IEffectTarget> targets)
        {
            Transform origin = caster.GetTransform();

            Collider[] colliders = Physics.OverlapSphere(
                origin.position,
                distance,
                1 << caster.GetEnemyLayer());

            foreach (var collider in colliders)
            {
                var target = collider.GetComponent<IEffectTarget>();
                if (target != null)
                {
                    targets.Add(target);
                }
            }
        }

        private void PlayVFX(IEffectTarget caster)
        {
            if (vfxPrefab == null) return;

            Transform t = caster.GetTransform();

            Destroy(Object.Instantiate(
                vfxPrefab,
                t.position + Vector3.up,
                t.rotation
            ), 10f);
        }

        public void Cast(IEffectTarget caster)
        {
            PlayVFX(caster);
            ApplyEffects(CollectTargets(caster));
        }
    }
}