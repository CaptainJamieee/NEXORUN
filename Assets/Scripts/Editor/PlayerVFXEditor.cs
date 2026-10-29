using Game.Components;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayerVFX))]
public class PlayerVFXEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();

        var component = (PlayerVFX)target;

        if(GUILayout.Button("Toggle Rainbow")) {
            Undo.RecordObject(component, "Rainbow");
            component.ToggleRainbow();
            EditorUtility.SetDirty(component);
        }

        if(GUILayout.Button("Make Invisible")) {
            Undo.RecordObject(component, "Invisible");
            component.ChangeCutoff(-1.15f);
            EditorUtility.SetDirty(component);
        }

        if(GUILayout.Button("Make Visible")) {
            Undo.RecordObject(component, "Visible");
            component.ChangeCutoff(1);
            EditorUtility.SetDirty(component);
        }

        if(GUILayout.Button("Assimilate")) {
            Undo.RecordObject(component, "Assimilate");
            component.TweenCutoff(1, 1.5f);
            EditorUtility.SetDirty(component);
        }

        if(GUILayout.Button("Dissimilate")) {
            Undo.RecordObject(component, "Dissimilate");
            component.TweenCutoff(-1.15f, 1.5f);
            EditorUtility.SetDirty(component);
        }

        serializedObject.ApplyModifiedProperties();
    }
}