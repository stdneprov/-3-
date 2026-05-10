using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class ImportTemporarytEffect : TemporaryEffect
    {
        public ImportTemporarytEffect() { }

        public ImportTemporarytEffect(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (configurationParams is ImportTemporaryEffectConfiguration conf)
            {
                IEffectTarget targetCopy = target.Clone();
                targetCopy = conf.effect.CreateEffect().Apply(targetCopy, conf.effect);
                return targetCopy;
            }

            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is ImportTemporaryEffectConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<ImportTemporaryEffectConfiguration>();
        }
    }
}