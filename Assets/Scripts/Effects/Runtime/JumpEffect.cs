using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class JumpEffect : TemporaryEffect
    {
        public JumpEffect() { }

        public JumpEffect(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (configurationParams is JumpEffectConfiguration conf)
            {

                IEffectTarget targetCopy = target.Clone();
                targetCopy.ChangeJump(conf.forcePart);
                return targetCopy;
            }
            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is JumpEffectConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<JumpEffectConfiguration>();
        }
    }
}