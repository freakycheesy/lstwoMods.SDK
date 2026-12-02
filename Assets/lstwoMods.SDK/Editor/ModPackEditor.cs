using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace lstwoMods.SDK.EditorInternal
{
    [CustomEditor(typeof(ModPack))]
    public class ModPackEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            var target = (ModPack)this.target;
            if (GUILayout.Button("Build"))
            {
                BuildModPack(target);
            }
        }

        public static void BuildModPack(ModPack target)
        {
            // Basic Info
            var serialized = target.Serialize();
            string dataJson = JsonUtility.ToJson(serialized, true);

            // Building Logic
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            Debug.Log("Project Root: " + projectRoot);
            string modPackFolder = Path.Combine(projectRoot, "BuiltModPacks", target.author + "." + target.name);
            Directory.CreateDirectory(modPackFolder);
            Debug.Log("Created directory: " + modPackFolder);
            BuildAssetBundles(modPackFolder, target);
            Debug.Log("Built AssetBundles");
            BuildAssemblies(projectRoot, modPackFolder, serialized);
            Debug.Log("Built Assemblies");

            File.WriteAllText(Path.Combine(modPackFolder, "data.json"), dataJson);
            Debug.Log("Build to: " + modPackFolder);
            EditorUtility.RevealInFinder(modPackFolder);
        }

        private static void BuildAssemblies(string projectRoot, string modPackFolder, CustomItems.CustomItemPackData serialized)
        {
            if (serialized.assemblyPaths.Length < 1) return;
            CompilationPipeline.RequestScriptCompilation(RequestScriptCompilationOptions.CleanBuildCache);
            string scriptAssembliesFolder = Path.Combine(projectRoot, "Library", "ScriptAssemblies");
            foreach(string assembly in serialized.assemblyPaths)
            { 
                string source = Path.Combine(scriptAssembliesFolder, assembly);
                string target = Path.Combine(modPackFolder, assembly);
                if(!File.Exists(source))
                {
                    Debug.LogWarning($"Assembly {assembly} not found in {scriptAssembliesFolder}. Skipping.");
                    continue;
                }
                if (File.Exists(target)) File.Replace(source, target, target + ".bak");
                else File.Copy(source, target);
            }
        }

        private static void BuildAssetBundles(string modPackFolder, ModPack target)
        {
            if (target.assetBundles.Length < 1) return;
            List<AssetBundleBuild> builds = new List<AssetBundleBuild>();
            foreach (var assetBundle in target.assetBundles)
            {
                foreach (var asset in assetBundle.assets)
                {
                    string assetPath = AssetDatabase.GetAssetPath(asset);
                    if (string.IsNullOrEmpty(assetPath)) continue;
                    AssetImporter importer = AssetImporter.GetAtPath(assetPath);
                    importer.assetBundleName = assetBundle.assetBundleName;
                }
                builds.Add(new() { 
                    assetBundleName = assetBundle.assetBundleName,
                    assetNames = AssetDatabase.GetAssetPathsFromAssetBundle(assetBundle.assetBundleName)
                });
            }
            if (builds.Count > 0)
            {
                BuildPipeline.BuildAssetBundles(modPackFolder,
                                                builds.ToArray(),
                                                BuildAssetBundleOptions.ChunkBasedCompression,
                                                BuildTarget.StandaloneWindows);
                Debug.Log($"Built {builds.Count} specific AssetBundles.");
            }
            else
            {
                Debug.Log("No AssetBundles matching criteria found to build.");
            }
        }
    }
}
