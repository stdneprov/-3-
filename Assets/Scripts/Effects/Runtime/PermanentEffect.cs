using UnityEngine;
using Abstractions;

namespace Effects.Runtime
{
    public abstract class PermanentEffect : BaseEffect
    {
        public PermanentEffect() : base() { }

        public PermanentEffect(ConfigurationParams config) : base(config) { }
    }
}
