using UnityEngine;
using Effects.Runtime;

namespace Effects.Runtime
{
    public class ImportPermanentEffectConfiguration : ConfigurationParams
    {
        [GraphAssetField]
        public EffectGraph effect;
    }
}