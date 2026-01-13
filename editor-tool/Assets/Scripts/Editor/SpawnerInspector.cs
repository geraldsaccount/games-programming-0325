using UnityEngine;
using UnityEditor;
using System.Linq; // Added for Linq usage

[CustomEditor(typeof(Spawner))]
public class SpawnerEditor : Editor
{
    private SerializedProperty prefabProperty;
    private SerializedProperty radiusProperty;
    private SerializedProperty countProperty;

    private void OnEnable()
    {
        prefabProperty = serializedObject.FindProperty("_prefab");
        radiusProperty = serializedObject.FindProperty("_radius");
        countProperty = serializedObject.FindProperty("_count");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        Spawner spawner = (Spawner)target;

        // 3. Use SerializedProperty for drawing fields to maintain Undo/Redo support

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Prefab", GUILayout.Width(40));
        EditorGUILayout.PropertyField(prefabProperty, GUIContent.none, GUILayout.MaxWidth(120));
        EditorGUILayout.LabelField("Count", GUILayout.Width(40));
        EditorGUILayout.PropertyField(countProperty, GUIContent.none, GUILayout.MaxWidth(40));
        EditorGUILayout.LabelField("Radius", GUILayout.Width(40));
        EditorGUILayout.PropertyField(radiusProperty, GUIContent.none, GUILayout.MaxWidth(60));

        EditorGUILayout.EndHorizontal();

        // --- Custom Button Logic ---
        if (GUILayout.Button("Test Spawn"))
        {
            // 4. Record the state of the Spawner *before* spawning
            Undo.RecordObject(spawner, "Test Spawn Objects");

            // Execute the custom method
            var createdObjects = spawner.Spawn();

            // 5. Register Undo for the created GameObjects
            if (createdObjects != null)
            {
                foreach (GameObject createdObject in createdObjects)
                {
                    Undo.RegisterCreatedObjectUndo(createdObject, "Test Spawn");
                }
            }
        }

        // 6. Apply all modified properties at the end
        serializedObject.ApplyModifiedProperties();
    }
}