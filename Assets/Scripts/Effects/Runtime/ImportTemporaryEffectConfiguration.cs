using UnityEngine;
using Effects.Runtime;

namespace Effects.Runtime
{

    public class ImportTemporaryEffectConfiguration : ConfigurationParams
    {
        [GraphAssetField]
        public EffectGraph effect;
    }
}