using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(MeshData))]
public class MeshDataInspector : Editor
{
    SerializedProperty showTriangles;
    SerializedProperty showNormals;
    SerializedProperty showTangents;
    SerializedProperty edgeColor;
    SerializedProperty normalColor;
    SerializedProperty tangentColor;
    SerializedProperty normalLength;
    SerializedProperty tagentLength;
    private void OnEnable()
    {
        // Link the serialized fields
        showTriangles = serializedObject.FindProperty("ShowTriangles");
        showNormals = serializedObject.FindProperty("ShowNormals");
        showTangents = serializedObject.FindProperty("ShowTangents");
        edgeColor = serializedObject.FindProperty("EdgeColor");
        normalColor = serializedObject.FindProperty("NormalColor");
        normalLength = serializedObject.FindProperty("NormalLength");
        tangentColor = serializedObject.FindProperty("TangentColor");
        tagentLength = serializedObject.FindProperty("TangentLength");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(showTriangles);
        if (showTriangles.boolValue)
        {
            EditorGUILayout.PropertyField(edgeColor);
        }
        EditorGUILayout.PropertyField(showNormals);
        if (showNormals.boolValue)
        {
            EditorGUILayout.PropertyField(normalColor);
            EditorGUILayout.PropertyField(normalLength);
        }
        EditorGUILayout.PropertyField(showTangents);
        if (showTangents.boolValue)
        {
            EditorGUILayout.PropertyField(tangentColor);
            EditorGUILayout.PropertyField(tagentLength);
        }
        serializedObject.ApplyModifiedProperties();
    }
}
