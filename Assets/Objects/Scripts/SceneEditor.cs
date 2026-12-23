using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneEditor : MonoBehaviour {
    public List<GameObject> objects = new List<GameObject>();
}

#if UNITY_EDITOR
[CustomEditor(typeof(SceneEditor))]
public class SceneEditorEditor : Editor {

    public override bool RequiresConstantRepaint() {
        return true;
    }

    public override void OnInspectorGUI() {
        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
        titleStyle.fontSize = 14;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        serializedObject.Update();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("objects"), true);
        serializedObject.ApplyModifiedProperties();

        SceneEditor holder = (SceneEditor)target;

        foreach(GameObject go in holder.objects) {
            if(go == null) continue;

            EditorGUILayout.LabelField(go.name, titleStyle);
            EditorGUILayout.Space(10);

            foreach(MonoBehaviour mb in go.GetComponents<MonoBehaviour>()) {
                if(mb == null || mb == holder) continue;

                SerializedObject so = new SerializedObject(mb);
                SerializedProperty prop = so.GetIterator();
                bool enterChildren = true;
                while (prop.NextVisible(enterChildren)) {
                    enterChildren = false;
                    if(prop.propertyPath == "m_Script") continue;
                    EditorGUILayout.PropertyField(prop, true);
                }
                so.ApplyModifiedProperties();
            }

            EditorGUILayout.Space();
        }
    }
}
#endif