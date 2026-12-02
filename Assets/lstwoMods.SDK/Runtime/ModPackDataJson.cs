using System;

namespace lstwoMods.SDK
{
    [Serializable]
    public struct ModPackDataJson
    {
        public string name;

        public string author;

        public string assetPath;

        public string[] assetPaths;

        public string assemblyPath;

        public string[] assemblyPaths;
    }
}
