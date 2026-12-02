#if UNITY_EDITOR
using HawkNetworking;
using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HawkNetworkBehaviour), true)]
public class HawkNetworkBehaviourEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var target = this.target as HawkNetworkBehaviour;
        if(target.GetAssetId() == Guid.Empty)
        {
            EditorGUILayout.HelpBox("This HawkNetworkBehaviour does not have a valid AssetId. Please generate a new GUID. DO NOT REUSE GUIDS!", MessageType.Warning);
        }
        base.OnInspectorGUI();

        if (GUILayout.Button("Generate GUID"))
        {
            // it doesnt work for some reason, so we just copy it to the clipboard instead and make your lazy ass paste it in the inspector
            //target.GetType().GetField("assetId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.FlattenHierarchy).SetValue(target, GUID.Generate().ToString());
            GUID guid = GUID.Generate();

            Debug.Log(guid, target);

            if(!EditorUtility.DisplayDialog("Generate GUID", "DO NOT REUSE THIS GUID\n" + guid.ToString(), "COPY GUID", "Cancel"))
            {
                return;
            }
            EditorGUIUtility.systemCopyBuffer = guid.ToString();
        }
    }
}
#endif