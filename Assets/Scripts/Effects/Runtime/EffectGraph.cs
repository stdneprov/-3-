using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Abstractions;

namespace Effects.Runtime
{
    public class EffectGraph : ScriptableObject, IEffectGraph
    {
        public List<EffectNodeData> nodes = new();
        public List<EdgeData> edges = new();

        public IEffect CreateEffect()
        {
            Debug.Log("Creating effect");
            var terminalNodes = nodes
                .Where(n => edges.All(e => e.outputNodeGuid != n.guid))
                .ToList();

            if (terminalNodes.Count == 0)
            {
                Debug.LogError("EffectGraph error: нет ноды без out-соединений");
                return null;
            }

            if (terminalNodes.Count > 1)
            {
                Debug.LogError("EffectGraph error: несколько нод без out-соединений");
                return null;
            }

            var terminalNode = terminalNodes[0];
            Debug.Log(terminalNode.GetEffectType());
            var effect = terminalNode.CreateEffect();


            return effect as IEffect;
        }

        public List<IEffect> GetInputEffects(string guid)
        {
            var effects = new List<IEffect>();

            foreach (var edge in edges)
            {
                if (edge.inputNodeGuid != guid)
                    continue;

                var inputNode = nodes
                    .FirstOrDefault(n => n.guid == edge.outputNodeGuid);

                if (inputNode == null)
                    continue;

                var effect = inputNode.CreateEffect();

                if (effect == null)
                    continue;

                effect.SetNodeGuid(inputNode.guid);

                effects.Add(effect as IEffect);
            }

            return effects;
        }
    }
}