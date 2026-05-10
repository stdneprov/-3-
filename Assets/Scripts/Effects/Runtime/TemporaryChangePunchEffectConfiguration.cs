using UnityEngine;
using Effects.Runtime;

namespace Effects.Runtime
{

    public class TemporaryChangePunchEffectConfiguration : ConfigurationParams
    {
        [GraphAssetField]
        public EffectGraph effect;
    }
}