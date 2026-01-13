using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class SpawnerManagerWindow : EditorWindow
{
    private Vector2 _scrollPos = Vector2.zero;
    private static Spawner _selectedSpawner;

    [MenuItem("Window/Spawner Manager")]
    public static void Open()
    {
        GetWindow<SpawnerManagerWindow>();
        List<Spawner> spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.InstanceID).ToList();
        _selectedSpawner = spawners.First();
    }

    public void OnGUI()
    {
        EditorGUILayout.LabelField("El Spawneros", EditorStyles.boldLabel);

        List<Spawner> spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.InstanceID).ToList();
        DrawSpawnerList(spawners);
        DrawSelectionDetails();
    }

    private void DrawSpawnerList(List<Spawner> spawners)
    {
        _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
        {
            spawners.ForEach(s => DrawListItem(s));
        }
        EditorGUILayout.EndScrollView();
        spawners.ForEach(s => Debug.Log(s));
    }

    private void DrawListItem(Spawner spawner)
    {
        bool isSelected = (_selectedSpawner == spawner);


        GUIStyle buttonStyle = new GUIStyle(EditorStyles.label);
        buttonStyle.alignment = TextAnchor.MiddleLeft;

        if (isSelected)
        {
            GUI.backgroundColor = Color.grey;
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(EditorGUIUtility.singleLineHeight));
            GUI.backgroundColor = Color.white; // Reset color

            // Draw the label on top of the box
            Rect lastRect = GUILayoutUtility.GetLastRect();
            EditorGUI.LabelField(lastRect, new GUIContent(spawner.name), EditorStyles.boldLabel);
        }
        else
        {
            // Draw a regular label
            EditorGUILayout.LabelField(spawner.name);
        }

        // 7. Add a button that, when clicked, selects the spawner and repaints the window
        if (Event.current.type == EventType.MouseDown && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
        {
            _selectedSpawner = spawner;
            // Optional: Select the object in the Hierarchy as well
            Selection.activeObject = spawner.gameObject;

            // Force the GUI to redraw immediately to show the selection change
            Repaint();
        }
    }
    private void DrawSelectionDetails()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Selected Spawner Details", EditorStyles.boldLabel);
        EditorGUILayout.Separator();

        if (_selectedSpawner != null)
        {
            // If the selected object was deleted from the scene, this reference will be null
            if (_selectedSpawner.gameObject == null)
            {
                _selectedSpawner = null;
                return;
            }

            // Draw the Inspector fields for the selected Spawner
            // We create an Editor instance for the selected object
            Editor selectedEditor = Editor.CreateEditor(_selectedSpawner);

            // Draw the default inspector (or your custom SpawnerEditor!)
            selectedEditor.OnInspectorGUI();

            // Clean up the temporary Editor instance
            // DestroyImmediate(selectedEditor);
        }
        else
        {
            EditorGUILayout.HelpBox("Select a Spawner from the list above.", MessageType.None);
        }
    }
}