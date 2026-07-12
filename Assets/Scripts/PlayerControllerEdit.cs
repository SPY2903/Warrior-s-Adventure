using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(PlayerController))]
public class PlayerControllerEdit : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        PlayerController playerController = (PlayerController)target;
        EditorGUILayout.LabelField("CurrentHealth", playerController.GetCurrentHealth().ToString());
        if (GUILayout.Button("Revival"))
        {
            playerController.Revival();
        }
    }
}
