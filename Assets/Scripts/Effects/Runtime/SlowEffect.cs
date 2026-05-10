using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class SlowEffect : TemporaryEffect
    {
        public SlowEffect() { }

        public SlowEffect(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            Debug.Log("Slow");
            if (configurationParams is SlowEffectConfiguration conf)
            {
                IEffectTarget targetCopy = target.Clone();
                targetCopy.ChangeSpeed(conf.speedPart);
                return targetCopy;
            }
            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is SlowEffectConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<SlowEffectConfiguration>();
        }
    }
}