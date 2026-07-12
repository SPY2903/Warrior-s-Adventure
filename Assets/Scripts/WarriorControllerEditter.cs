using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

//[CustomEditor(typeof(WarriorController))]
public class WarriorControllerEditter : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        WarriorController warriorController = (WarriorController)target;
        EditorGUILayout.LabelField("CurrentHealth", warriorController.GetCurrentHealth().ToString());
        if (GUILayout.Button("Revival"))
        {
            warriorController.Revival();
        }
    }
}
