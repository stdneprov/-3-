using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    [System.Serializable]
    public class HealthEffect : PermanentEffect
    {
        public HealthEffect() { }

        public HealthEffect(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (configurationParams is HealthEffectConfiguration conf)
            {
                target.ChangeHealth(conf.health);
                Debug.Log($"Healf {conf.health}");
            } else if (configurationParams == null)
            {
                Debug.Log($"Healf config is null");
            }
            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is HealthEffectConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<HealthEffectConfiguration>();
        }
    }
}