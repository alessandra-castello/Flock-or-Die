using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(CompositeRule))]
public class CompositeRuleEditor : Editor {
    public override void OnInspectorGUI() {
        CompositeRule cr = (CompositeRule)target;
        EditorGUI.BeginChangeCheck();
        if(cr.rules == null || cr.rules.Length == 0) EditorGUILayout.HelpBox("No rules in array.", MessageType.Warning); else {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Rules", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            EditorGUILayout.LabelField("Strengths", EditorStyles.boldLabel, GUILayout.Width(60));
            EditorGUILayout.EndHorizontal();
            for(int i = 0; i < cr.rules.Length; i++) {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(i.ToString(), GUILayout.Width(20));
                cr.rules[i] = (FlockingRule)EditorGUILayout.ObjectField(cr.rules[i], typeof(FlockingRule), false);
                cr.strengths[i] = EditorGUILayout.FloatField(cr.strengths[i], GUILayout.Width(60));
                EditorGUILayout.EndHorizontal();
            }
        }
        EditorGUILayout.Space();
        EditorGUILayout.BeginHorizontal();
        if(GUILayout.Button("Add Rule")) AddRule(cr);
        if(cr.rules != null && cr.rules.Length > 0) if(GUILayout.Button("Remove Last Rule")) RemoveRule(cr);
        EditorGUILayout.EndHorizontal();
        if(EditorGUI.EndChangeCheck()) EditorUtility.SetDirty(cr);
    }
    
    private void AddRule(CompositeRule cr) {
        int oldCount = (cr.rules != null) ? cr.rules.Length : 0;
        System.Array.Resize(ref cr.rules, oldCount + 1);
        System.Array.Resize(ref cr.strengths, oldCount + 1);
        cr.strengths[oldCount] = 1f;
    }

    private void RemoveRule(CompositeRule cr) {
        if(cr.rules == null || cr.rules.Length == 0) return;
        int newCount = cr.rules.Length - 1;
        System.Array.Resize(ref cr.rules, newCount);
        System.Array.Resize(ref cr.strengths, newCount);
    }
}