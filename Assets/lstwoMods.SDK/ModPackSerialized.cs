using System;
using UnityEngine;

namespace lstwoMods.SDK
{
    [Serializable]
    public struct ModPackSerialized
    {
        public string name;
        public string author;
        public string[] assetPaths;
        public string[] assemblyPaths;

        public string ToJson()
        {
            return JsonUtility.ToJson(this, true);
        }
    }
}
