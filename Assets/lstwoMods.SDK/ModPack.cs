using System.Linq;
using UnityEditorInternal;
using UnityEngine;

namespace lstwoMods.SDK
{
    [CreateAssetMenu(fileName = "New Mod Pack", menuName = "lstwoMods/Create New Mod Pack")]
    public class ModPack : ScriptableObject
    {
        public new string name;
        public string author;
        public lstwoModsAssetBundle[] assetBundles;
        public AssemblyDefinitionAsset[] assemblies;

        public CustomItems.CustomItemPackData Serialize()
        {
            var serialized = new CustomItems.CustomItemPackData
            {
                name = name,
                author = author,
                assetPaths = assetBundles.Select(x => x.assetBundleName).ToArray(),
                assemblyPaths = assemblies.Select(x => x.name + ".dll").ToArray()
            };
            return serialized;
        }
    }

}