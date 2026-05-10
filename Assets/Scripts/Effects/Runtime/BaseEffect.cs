using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    public abstract class BaseEffect : IEffect
    {
        protected ConfigurationParams configurationParams;
        public string nodeGuid;
        public BaseEffect() { }

        public BaseEffect(ConfigurationParams config)
        {
            configurationParams = config;
        }

        public virtual IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            return target;
        }

        public virtual ConfigurationParams GetConfig() => configurationParams;

        public virtual void SetConfig(ConfigurationParams config)
        {
            configurationParams = config;
        }

        public void SetNodeGuid(string guid)
        {
            nodeGuid = guid;
        }
    }
}
