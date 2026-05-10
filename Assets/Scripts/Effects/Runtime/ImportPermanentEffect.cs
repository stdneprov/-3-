using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class ImportPermanentEffect : PermanentEffect
    {
        public ImportPermanentEffect() { }

        public ImportPermanentEffect(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (configurationParams is ImportPermanentEffectConfiguration conf)
            {
                conf.effect.CreateEffect().Apply(target, conf.effect);
            }

            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is ImportPermanentEffectConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<ImportPermanentEffectConfiguration>();
        }
    }
}