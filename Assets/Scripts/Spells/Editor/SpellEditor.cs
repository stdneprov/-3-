using UnityEditor;
using UnityEngine;
using Spells.Runtime;

namespace Spells.Editor
{
    [CustomEditor(typeof(Spell))]
    public class SpellEditor : UnityEditor.Editor
    {
        SerializedProperty type;
        SerializedProperty distance;
        SerializedProperty permanentEffects;
        SerializedProperty temporaryEffects;
        SerializedProperty vfxPrefab;

        void OnEnable()
        {
            type = serializedObject.FindProperty("type");
            vfxPrefab = serializedObject.FindProperty("vfxPrefab");
            distance = serializedObject.FindProperty("distance");
            permanentEffects = serializedObject.FindProperty("permanentEffects");
            temporaryEffects = serializedObject.FindProperty("temporaryEffects");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawHeader();
            DrawBaseSettings();
            DrawEffects();

            serializedObject.ApplyModifiedProperties();
        }

        void DrawSpellHeader()
        {
            EditorGUILayout.LabelField("Spell", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);
        }

        void DrawBaseSettings()
        {
            EditorGUILayout.LabelField("Base Settings", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(type);
            EditorGUILayout.PropertyField(distance, new GUIContent("Distance"));
            EditorGUILayout.PropertyField(vfxPrefab, new GUIContent("VFX Prefab"));

            EditorGUILayout.Space(8);
        }

        void DrawEffects()
        {
            DrawEffectList(permanentEffects, "Permanent Effects", isPermanent: true);
            DrawEffectList(temporaryEffects, "Temporary Effects", isPermanent: false);
        }

        void DrawEffectList(
            SerializedProperty list,
            string label,
            bool isPermanent)
        {
            EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

            for (int i = 0; i < list.arraySize; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);

                EditorGUILayout.BeginVertical("box");

                DrawEffectInstance(element, isPermanent);

                EditorGUILayout.Space(4);

                if (GUILayout.Button("Remove Effect"))
                {
                    list.DeleteArrayElementAtIndex(i);
                    break;
                }

                EditorGUILayout.EndVertical();
            }

            if (GUILayout.Button($"Add {label}"))
            {
                list.InsertArrayElementAtIndex(list.arraySize);
            }

            EditorGUILayout.Space(10);
        }

        void DrawEffectInstance(
            SerializedProperty element,
            bool isPermanent)
        {
            EditorGUI.indentLevel++;

            SerializedProperty graph = element.FindPropertyRelative("effect");
            SerializedProperty duration = element.FindPropertyRelative("duration");
            SerializedProperty period = element.FindPropertyRelative("period");

            EditorGUILayout.PropertyField(graph, new GUIContent("Effect Graph"));

            if (isPermanent)
            {
                EditorGUILayout.PropertyField(period, new GUIContent("Period"));
                EditorGUILayout.PropertyField(duration, new GUIContent("Duration"));
            }
            else
            {
                EditorGUILayout.PropertyField(duration, new GUIContent("Duration"));
            }

            EditorGUI.indentLevel--;
        }
    }
}
