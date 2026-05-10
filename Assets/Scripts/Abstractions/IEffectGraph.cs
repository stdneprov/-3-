using System.Collections.Generic;

namespace Abstractions
{
    public interface IEffectGraph
    {
        IEffect CreateEffect();
        List<IEffect> GetInputEffects(string guid);
    }
}