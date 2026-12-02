using System;
using UnityEngine.Serialization;

namespace lstwoMods.SDK
{
    [Serializable]
    public struct AssetBundle
    {
        public string assetBundleName;

        public UnityEngine.Object[] assets;
    }

}