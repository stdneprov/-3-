using UnityEngine;
using Abstractions;
using System.Linq;

namespace Effects.Runtime
{
    public class PermanentEffectComposer : PermanentEffect
    {
        public PermanentEffectComposer() { }
        public PermanentEffectComposer(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (graph == null)
                return target;

            var effects = graph.GetInputEffects(nodeGuid);

            foreach (var effect in effects)
            {
                effect.Apply(target, graph);
            }

            return target;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is PermanentEffectComposerConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<PermanentEffectComposerConfiguration>();
        }
    }

    
}