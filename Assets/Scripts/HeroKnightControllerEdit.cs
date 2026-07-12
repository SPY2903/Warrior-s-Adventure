using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(HeroKnightController))]
public class HeroKnightControllerEdit : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        HeroKnightController heroKnightController = (HeroKnightController)target;
        if (GUILayout.Button("Revival"))
        {
            heroKnightController.revival();
        }
    }
}
