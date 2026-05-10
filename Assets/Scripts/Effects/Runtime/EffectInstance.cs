using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class EffectInstance : IEffectInstance
    {
        public EffectGraph effect;
        public float duration;
        public float period;

        public EffectInstance() { }

        public EffectInstance(IEffectGraph _effect, float _duration, float _period) {
            effect = _effect as EffectGraph;
            duration = _duration;
            period = _period;
        }

        public IEffectGraph GetEffect()
        {
            return effect as IEffectGraph;
        }
        public float GetDuration()
        {
            return duration;
        }
        public float GetPeriod()
        {
            return period;
        }
    }
}
