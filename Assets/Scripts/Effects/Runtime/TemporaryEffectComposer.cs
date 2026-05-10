using UnityEngine;
using Abstractions;
using System.Linq;

namespace Effects.Runtime
{
    public class TemporaryEffectComposer : TemporaryEffect
    {
        public TemporaryEffectComposer() { }
        public TemporaryEffectComposer(ConfigurationParams config) : base(config) { }

        public override IEffectTarget Apply(IEffectTarget target, IEffectGraph graph)
        {
            if (graph == null)
                return target;

            IEffectTarget targetCopy = target.Clone();

            var effects = graph.GetInputEffects(nodeGuid);

            foreach (var effect in effects)
            {
                targetCopy = effect.Apply(targetCopy, graph);

            }

            Debug.Log($"Nodes to compose: {effects.Count}");

            return targetCopy;
        }

        public override void SetConfig(ConfigurationParams config)
        {
            if (config is TemporaryEffectComposerConfiguration)
                configurationParams = config;
            else
                configurationParams = ScriptableObject.CreateInstance<TemporaryEffectComposerConfiguration>();
        }
    }
}