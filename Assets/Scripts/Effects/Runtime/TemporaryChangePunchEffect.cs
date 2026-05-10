using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class TemporaryChangePunchEffect : TemporaryEffect
    {
        public TemporaryChangePunchEffect() { }

        public TemporaryChangePunchEffect(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (configurationParams is TemporaryChangePunchEffectConfiguration conf)
            {
                IEffectTarget targetCopy = target.Clone();
                targetCopy.ChangePunchEffect(conf.effect);
                return targetCopy;
            }

            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is TemporaryChangePunchEffectConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<TemporaryChangePunchEffectConfiguration>();
        }
    }
}