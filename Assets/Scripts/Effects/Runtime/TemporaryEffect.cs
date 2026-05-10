using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    public abstract class TemporaryEffect : BaseEffect
    {
        public TemporaryEffect() : base() { }

        public TemporaryEffect(ConfigurationParams config) : base(config) { }
    }
}
