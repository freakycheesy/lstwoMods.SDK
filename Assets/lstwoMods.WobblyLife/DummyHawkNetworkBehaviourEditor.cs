#if UNITY_EDITOR
using CustomItems.Unity;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DummyHawkNetworkBehaviour))]
public class DummyHawkNetworkBehaviourEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var target = (DummyHawkNetworkBehaviour)this.target;
        base.OnInspectorGUI();
        if(GUILayout.Button("Generate AssetId"))
        {
            EditorUtility.SetDirty(target);
            target.m_assetId = System.Guid.NewGuid().ToString();
            AssetDatabase.SaveAssetIfDirty(target);
        }
    }
}
#endif